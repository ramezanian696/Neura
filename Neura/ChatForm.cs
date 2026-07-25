using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace Neura
{

    public partial class ChatForm : Form
    {
        private string ChatsDirectory =>
        Path.Combine(Application.StartupPath, "Chats");

        private LoginForm _logfrm;
        private LoginForm logfrm => _logfrm ??= new LoginForm();

        private string? ActiveModel = null;
        private bool isSending;
        private bool isProcessingQueue = false;
        private bool isDarkTheme = true;

        private string lastLoadedChatOriginalName = null; // ذخیره نام اصلی آخرین چت بارگذاری شده


        private string? currentChatFilePath = null;

        private static readonly HttpClient client = new HttpClient() { Timeout = TimeSpan.FromSeconds(30) };
        private readonly ConcurrentQueue<string> messageQueue = new ConcurrentQueue<string>();
        List<ChatMessage> chatHistory = new List<ChatMessage>();

        // رنگ‌ها
        private Color lightBackColor = Color.White;
        private Color lightForeColor = Color.Black;
        private Color lightButtonColor = Color.LightGray;

        private Color darkBackColor = Color.FromArgb(30, 30, 30);
        private Color darkForeColor = Color.White;
        private Color darkButtonColor = Color.DimGray;

        private Color lightMenuBackColor = Color.White;
        private Color lightMenuForeColor = Color.Black;

        private Color darkMenuBackColor = Color.FromArgb(45, 45, 45);
        private Color darkMenuForeColor = Color.White;

        //private Color userMessageColor = Color.LightGreen;
        //private Color botMessageColor = Color.White;

        private static readonly string DefaultSystemPrompt =
            "You are a helpful assistant. Always reply in the same language the user writes in (English or Persian/Farsi), and never switch roles or language mid-conversation.";

        public ChatForm()
        {
            InitializeComponent();
            chatHistory.Add(new ChatMessage
            {
                role = "system",
                content = DefaultSystemPrompt,
                timestamp = DateTime.Now
            });
            this.MinimumSize = new Size(486, 398);
            rtbChat.MouseUp += rtbChat_MouseUp;
        }
        public class ChatMessage
        {
            public string role { get; set; }
            public string content { get; set; }
            public DateTime timestamp { get; set; } = DateTime.Now; // زمان ارسال پیام
            public bool pinned { get; set; } = false; // وضعیت پین برای چت
        }

        class CustomMenuRenderer : ToolStripProfessionalRenderer
        {
            public Color SeparatorBackColor { get; set; } = Color.FromArgb(45, 45, 45);
            public Color SeparatorLineColor { get; set; } = Color.Gray;

            protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
            {
                Rectangle rect = e.Item.ContentRectangle;
                using (SolidBrush backBrush = new SolidBrush(SeparatorBackColor))
                {
                    e.Graphics.FillRectangle(backBrush, rect);
                }

                using (Pen pen = new Pen(SeparatorLineColor, 1))
                {
                    int y = rect.Top + rect.Height / 2;
                    e.Graphics.DrawLine(pen, rect.Left + 5, y, rect.Right - 5, y);
                }
            }
        }



        private readonly string[] AvailableModels =
 {
    // ===== قوی‌ترین مدل‌ها (اولویت اول) =====
    "meta-llama/llama-4-maverick-17b-128e-instruct",
    "llama-3.3-70b-versatile",
    "qwen/qwen3-32b",
    "deepseek-r1-distill-llama-70b",
    "moonshotai/kimi-k2-instruct",
    "meta-llama/llama-4-scout-17b-16e-instruct",
    "llama3-70b-8192",

    // ===== مدل‌های سبک‌تر (اولویت پایین‌تر) =====
    "mixtral-8x7b-32768",
    "gemma2-9b-it",
    "llama-3.1-8b-instant",
    "llama3-8b-8192",
    "allam-2-7b-instruct"
};


        public enum AppLanguage
        {
            English,
            Persian
        }


        private async void ChatForm_Load(object sender, EventArgs e)
        {
            btnSend.Focus();
            btnSend.Enabled = false;

            menuStrip1.Renderer = new CustomMenuRenderer();
            ApplyLanguage(LoadLanguage());
            if (!Directory.Exists(ChatsDirectory))
                Directory.CreateDirectory(ChatsDirectory);
            client.DefaultRequestHeaders.Clear();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Program.UserApiKey);
            CenterPanelAndLabel();

            RemoveLoadedTagFromChats();

            LoadSavedChats();
            LoadChatsToMenu();
            ApplyTheme(true);
            ApplyMenuTheme(true);
            await DetectBestModelAsync();

            if (ActiveModel == null)
            {
                string baseMsg = Properties.Settings.Default.Language == "en"
                    ? "No available Grok model was found for this API key."
                    : "هیچ مدلی برای این کلید در دسترس نیست.";

                if (!string.IsNullOrEmpty(lastModelDetectionError))
                    baseMsg += "\r\n\r\n" + lastModelDetectionError;

                MessageBox.Show(
                    baseMsg,
                    "Model Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            else
            {
                this.Text = $"Neura - {ActiveModel}";
            }



            progressBar1.Enabled = false;
            progressBar1.Visible = false;
            btnSend.Enabled = true;
        }

        private string lastModelDetectionError = null;

        private async Task DetectBestModelAsync()
        {
            lastModelDetectionError = null;

            try
            {
                var response = await client.GetAsync("https://api.groq.com/openai/v1/models");
                string body = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    lastModelDetectionError =
                        $"{(int)response.StatusCode} {response.StatusCode} => {body}";
                    ActiveModel = null;
                    return;
                }

                using var doc = JsonDocument.Parse(body);
                var availableIds = doc.RootElement
                    .GetProperty("data")
                    .EnumerateArray()
                    .Select(m => m.GetProperty("id").GetString())
                    .Where(id => id != null)
                    .ToHashSet();

                foreach (var model in AvailableModels)
                {
                    if (availableIds.Contains(model))
                    {
                        ActiveModel = model;
                        return;
                    }
                }

                lastModelDetectionError =
                    "کلید معتبر است اما هیچ‌کدام از مدل‌های موردنظر برنامه در لیست مدل‌های این کلید پیدا نشد.";
                ActiveModel = null;
            }
            catch (Exception ex)
            {
                lastModelDetectionError = ex.Message;
                ActiveModel = null;
            }
        }



        private void ApplyLanguage(string lang)
        {
            if (lang == "fa")
            {
                // منوها
                fileToolStripMenuItem.Text = "فایل";
                editToolStripMenuItem.Text = "ویرایش";
                settingsToolStripMenuItem.Text = "تنظیمات";
                helpToolStripMenuItem.Text = "راهنما";

                newChatToolStripMenuItem.Text = "چت جدید";
                loadChatToolStripMenuItem1.Text = "بارگذاری چت";
                saveChatAstxtToolStripMenuItem.Text = "خروجی گرفتن";
                deleteApiKeyToolStripMenuItem.Text = "پاک کردن API Key";
                exitToolStripMenuItem.Text = "خروج";



                clearChatToolStripMenuItem.Text = "پاک کردن چت";
                deleteAllToolStripMenuItem.Text = "حذف همه چت‌ها";

                aboutToolStripMenuItem.Text = "درباره";
                howToGetAPIToolStripMenuItem.Text = "چگونه API key بگیریم؟";


                themeToolStripMenuItem.Text = "تم ها";
                darkToolStripMenuItem.Text = "تیره";
                lightToolStripMenuItem.Text = "روشن";
                languageToolStripMenuItem.Text = "زبان";
                englishToolStripMenuItem.Text = "English";
                persianToolStripMenuItem.Text = "فارسی";
                changeFontToolStripMenuItem.Text = "تغییر فونت";

                // دکمه‌ها
                //btnSend.Text = "ارسال";
                txtMessage.PlaceholderText = " هر سوالی داری بپرس ";

                // راست‌چین
                menuStrip1.RightToLeft = RightToLeft.Yes;
                txtMessage.RightToLeft = RightToLeft.Yes;

                englishToolStripMenuItem.Checked = false;
                persianToolStripMenuItem.Checked = true;
            }
            else
            {

                // Menus
                fileToolStripMenuItem.Text = "File";
                editToolStripMenuItem.Text = "Edit";
                settingsToolStripMenuItem.Text = "Settings";
                helpToolStripMenuItem.Text = "Help";

                newChatToolStripMenuItem.Text = "New Chat";
                loadChatToolStripMenuItem1.Text = "Load Chat";
                saveChatAstxtToolStripMenuItem.Text = "Export Chat";
                //exitToolStripMenuItem.Text = "Exit";
                deleteApiKeyToolStripMenuItem.Text = "Delete API Key";
                exitToolStripMenuItem.Text = "Exit";

                clearChatToolStripMenuItem.Text = "Clear Chat";
                deleteAllToolStripMenuItem.Text = "Delete All Chats";

                aboutToolStripMenuItem.Text = "About";
                howToGetAPIToolStripMenuItem.Text = "How to Get API Key?";

                themeToolStripMenuItem.Text = "Themes";
                darkToolStripMenuItem.Text = "Dark";
                lightToolStripMenuItem.Text = "Light";
                languageToolStripMenuItem.Text = "Language";
                englishToolStripMenuItem.Text = "English";
                persianToolStripMenuItem.Text = "فارسی";
                changeFontToolStripMenuItem.Text = "Change Font";


                btnSend.Text = "Send";
                txtMessage.PlaceholderText = " Ask anything ";
                // چپ‌چین
                menuStrip1.RightToLeft = RightToLeft.No;
                txtMessage.RightToLeft = RightToLeft.No;

                englishToolStripMenuItem.Checked = true;
                persianToolStripMenuItem.Checked = false;
            }
        }

        private void SaveLanguage(string lang)
        {

            Properties.Settings.Default.Language = lang;
            Properties.Settings.Default.Save();
        }

        private string LoadLanguage()
        {
            return Properties.Settings.Default.Language ?? "en";
        }

        private void CenterPanelAndLabel()
        {
            panel2.Left = (panel1.ClientSize.Width - panel2.Width) / 2;
            panel2.Top = (panel1.ClientSize.Height - panel2.Height) / 2;
        }

        private bool IsInternetAvailable() => NetworkInterface.GetIsNetworkAvailable();

        // ارسال پیام و مدیریت queue
        private void BtnSend_Click(object sender, EventArgs e)
        {
            string msg = txtMessage.Text.Trim();
            if (string.IsNullOrEmpty(msg)) return;

            chatHistory.Add(new ChatMessage
            {
                role = "user",
                content = msg,
                timestamp = DateTime.Now
            });
            AppendMessage("You", msg);
            txtMessage.Clear();

            messageQueue.Enqueue(msg);

            if (!isProcessingQueue)
            {
                progressBar1.Enabled = true;
                progressBar1.Visible = true;
                _ = ProcessQueueAsync();
            }

            rtbChat.ScrollToCaret();
        }

        private async Task ProcessQueueAsync()
        {
            isProcessingQueue = true;

            while (messageQueue.TryDequeue(out string userMessage))
            {
                if (!IsInternetAvailable())
                {
                    progressBar1.Enabled = false;
                    progressBar1.Visible = false;

                    if (Properties.Settings.Default.Language == "en")
                    {
                        rtbChat.AppendText("No internet connection\r\nPlease make sure your internet is active");
                        continue;
                    }
                    else if (Properties.Settings.Default.Language == "fa")
                    {
                        rtbChat.AppendText("اتصال به اینترنت برقرار نیست\r\nبررسی کنید که اینترنت شما فعال باشد");
                        continue;
                    }
                }

                btnSend.Enabled = false;
                loadChatToolStripMenuItem1.Enabled = false;
                newChatToolStripMenuItem.Enabled = false;
                foreach (ToolStripMenuItem item in loadChatToolStripMenuItem1.DropDownItems)
                {
                    item.Enabled = false;
                }
                isSending = true;

                string response = await SendMessageToOpenAIWithRetry(userMessage);

                progressBar1.Enabled = false;
                progressBar1.Visible = false;

                chatHistory.Add(new ChatMessage
                {
                    role = "assistant",
                    content = response,
                    timestamp = DateTime.Now
                });
                // پاک کردن قدیمی‌ترین جفت پیام (user + assistant) برای محدود نگه‌داشتن اندازه‌ی context
                // ایندکس ۰ (system prompt) و پیام‌های پین‌شده هرگز حذف نمی‌شوند
                while (chatHistory.Count > 20)
                {
                    int removeIndex = chatHistory.FindIndex(1, m => !m.pinned);
                    if (removeIndex == -1) break; // همه چیز پین شده، دیگه چیزی برای حذف نیست
                    chatHistory.RemoveAt(removeIndex);
                }

                AppendMessage("Bot", response);
                AutoSaveCurrentChat();
                rtbChat.ScrollToCaret();

                await Task.Delay(500);
                loadChatToolStripMenuItem1.Enabled = true;
                newChatToolStripMenuItem.Enabled = true;
                foreach (ToolStripMenuItem item in loadChatToolStripMenuItem1.DropDownItems)
                {
                    item.Enabled = true;
                }
                isSending = false;
                btnSend.Enabled = true;
            }

            isProcessingQueue = false;
        }

        private async Task<string> SendMessageToOpenAIWithRetry(string message, int retries = 3)
        {
            if (string.IsNullOrEmpty(ActiveModel))
            {
                return Properties.Settings.Default.Language == "en"
                    ? "No active model is set for this API key. Please check the earlier \"Model Error\" message for details."
                    : "هیچ مدلی برای این کلید فعال نشده است. برای جزئیات، پیام «خطای مدل» که هنگام باز شدن برنامه نمایش داده شد را بررسی کنید.";
            }

            try
            {
                var apiMessages = chatHistory.Select(m => new { role = m.role, content = m.content });
                var body = new { model = ActiveModel, messages = apiMessages };
                var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
                var response = await client.PostAsync("https://api.groq.com/openai/v1/chat/completions", content);

                if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests && retries > 0)
                {
                    await Task.Delay(500);
                    return await SendMessageToOpenAIWithRetry(message, retries - 1);
                }
                if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                {
                    string errorBody = await response.Content.ReadAsStringAsync();

                    if (Properties.Settings.Default.Language == "en")
                        return $"Error 429 => Too many requests / quota issue\r\nDetails:\r\n{errorBody}";
                    else
                        return $"429 => درخواست زیاد یا اتمام اعتبار (quota)\r\nجزئیات:\r\n{errorBody}";

                }
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    if (Properties.Settings.Default.Language == "en")
                        return "401 => Invalid API Key\r\nPlease check your API key and try again";
                    else if (Properties.Settings.Default.Language == "fa")
                        return "401 => کلید دسترسی اشتباه است\r\nلطفاً کلید دسترسی را بررسی کرده و دوباره تلاش کنید";
                }
                if (!response.IsSuccessStatusCode)
                {
                    string errorBody = await response.Content.ReadAsStringAsync();

                    if (Properties.Settings.Default.Language == "en")
                        return $"{(int)response.StatusCode} => A server error occurred\r\nPlease try again in a few moments\r\n{errorBody}";
                    else
                        return $"{(int)response.StatusCode} => مشکلی از سمت سرور پیش آمده است \r\nکمی صبر کنید و دوباره امتحان کنید\r\n{errorBody}";
                }
                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                return doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
            }
            catch
            {
                if (Properties.Settings.Default.Language == "fa")
                {
                    return "اُه! یه خطای عجیب رخ داد 😕\r\n" +
"لطفاً یه بار دیگه امتحان کن یا برنامه رو ببند و دوباره باز کن\r\n" +
"احتمالاً اینترنتت قطع شده یا خود سوال یه مشکلی داره";
                }
                else
                {
                    return "Oops! Something strange happened 😕\r\n" +
"Please try again or restart the app\r\n" +
"Your internet connection or the question itself might be causing the issue."
;
                }
            }
        }

        // نمایش پیام در RichTextBox
        private void AppendMessage(string sender, string msg, DateTime? time = null, bool pinned = false)
        {
            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.SelectionLength = 0;

            string timeStr = (time ?? DateTime.Now).ToString("HH:mm");

            string displayText = msg;

            // اگر پیام پین شده است، علامت 📌 اضافه کن
            if (pinned)
                displayText = "📌 " + displayText;

            int startIndex, length;

            if (sender == "You")
            {
                // ساعت قبل پیام برای کاربر
                displayText = $"{displayText}\r <{timeStr}>\n\n";
                rtbChat.SelectionAlignment = HorizontalAlignment.Right;
                startIndex = rtbChat.TextLength + displayText.Length - timeStr.Length - 4;
                length = timeStr.Length + 2;             
            }
            else
            {
                // ساعت بعد پیام برای ربات
                displayText = $"{displayText} \r<{timeStr}> \n\n";
                rtbChat.SelectionAlignment = HorizontalAlignment.Left;
                startIndex = rtbChat.TextLength + displayText.Length - timeStr.Length - 7; 
                length = timeStr.Length + 4;
            }

            // اضافه کردن متن
            rtbChat.AppendText(displayText);
                
            // اعمال فونت کوچکتر روی ساعت
            rtbChat.Select(startIndex, length);
            rtbChat.SelectionFont = new Font(rtbChat.Font.FontFamily, 8, FontStyle.Regular);
            rtbChat.SelectionColor = Color.Gray;

            // برگشت به انتهای متن و تنظیم alignment
            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.SelectionLength = 0;
            rtbChat.SelectionAlignment = HorizontalAlignment.Left;
        }


        private void RefreshTimeFonts()
        {
            int index = 0;
            while (index < rtbChat.TextLength)
            {
                int start = rtbChat.Text.IndexOf('<', index);
                if (start == -1) break;
                int end = rtbChat.Text.IndexOf('>', start);
                if (end == -1) break;

                rtbChat.Select(start, end - start + 1);
                rtbChat.SelectionColor = Color.Gray; // رنگ خاکستری ثابت

                index = end + 1;
            }

            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.SelectionLength = 0;
            rtbChat.SelectionAlignment = HorizontalAlignment.Left;
        }

        // تغییر تم
        private void ApplyTheme(bool isDark)
        {
            isDarkTheme = isDark;
            Color backColor = isDark ? darkBackColor : lightBackColor;
            Color foreColor = isDark ? darkForeColor : lightForeColor;
            Color buttonColor = isDark ? darkButtonColor : lightButtonColor;

            this.BackColor = backColor;
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl == panel3) continue;

                if (ctrl is Panel || ctrl is GroupBox)
                {
                    ctrl.BackColor = backColor;
                    foreach (Control child in ctrl.Controls)
                    {
                        if (child == panel3) continue;
                        child.BackColor = backColor;
                        child.ForeColor = foreColor;
                        if (child is Button btn) btn.BackColor = buttonColor;
                    }
                }
                else
                {
                    ctrl.BackColor = backColor;
                    ctrl.ForeColor = foreColor;
                    if (ctrl is Button btn) btn.BackColor = buttonColor;
                }
            }

            rtbChat.BackColor = backColor;
            rtbChat.SelectAll();
            rtbChat.SelectionColor = foreColor;
            rtbChat.DeselectAll();



            txtMessage.BackColor = backColor;
            txtMessage.ForeColor = foreColor;
        }

        private void ApplyMenuTheme(bool isDark)
        {
            Color backColor = isDark ? darkMenuBackColor : lightMenuBackColor;
            Color foreColor = isDark ? darkMenuForeColor : lightMenuForeColor;

            menuStrip1.BackColor = backColor;
            menuStrip1.ForeColor = foreColor;

            foreach (ToolStripMenuItem item in menuStrip1.Items)

            {

                ApplyToolStripItemTheme(item, backColor, foreColor);
            }
            menuStrip1.Renderer = new CustomMenuRenderer
            {
                SeparatorBackColor = isDark
            ? Color.FromArgb(45, 45, 45)
            : Color.White,

                SeparatorLineColor = isDark
            ? Color.DimGray
            : Color.LightGray
            };

            menuStrip1.BackColor = isDark
                ? Color.FromArgb(45, 45, 45)
                : Color.White;
        }

        private void ApplyToolStripItemTheme(ToolStripMenuItem item, Color backColor, Color foreColor)
        {
            item.BackColor = backColor;
            item.ForeColor = foreColor;

            foreach (ToolStripItem subItem in item.DropDownItems)
            {
                if (subItem.Text == "Delete" || (subItem.Text == "Pin"))
                    subItem.BackColor = backColor;
                else if (subItem is ToolStripMenuItem subMenuItem)
                    ApplyToolStripItemTheme(subMenuItem, backColor, foreColor);
                else
                {
                    subItem.BackColor = backColor;
                    subItem.ForeColor = foreColor;
                }
            }
        }

        private void deleteAPIKeyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to delete the API Key?\r\n", "Delete API Key", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                ApiKeyManager.DeleteApiKey();
                Program.UserApiKey = null;
                if (Properties.Settings.Default.Language == "en")
                {
                    MessageBox.Show("API Key has been deleted ✅");
                }
                else if (Properties.Settings.Default.Language == "fa")
                {
                    MessageBox.Show("✅ کلید شما حذف شد");
                }

                this.Hide();
                logfrm.Show();
            }
        }

        private void newChatToolStripMenuItem_Click(object sender, EventArgs e)
        {


            if (!string.IsNullOrEmpty(lastLoadedChatOriginalName))
            {
                string chatsDir = Path.Combine(Application.StartupPath, "Chats");
                string loadedPath = Path.Combine(chatsDir, lastLoadedChatOriginalName + " (Loaded).json");
                string originalPath = Path.Combine(chatsDir, lastLoadedChatOriginalName + ".json");

                if (File.Exists(loadedPath))
                    File.Move(loadedPath, originalPath, true);
            }


            AutoSaveCurrentChat(); // فقط قبل از پاک کردن چت فعلی ذخیره کن

            rtbChat.Clear();
            chatHistory.Clear();

            chatHistory.Add(new ChatMessage { role = "system", content = DefaultSystemPrompt, timestamp = DateTime.Now });

            // مهم: مسیر فایل قبلی را ریست کن تا چت جدید فایل جدید بسازد
            currentChatFilePath = null;

            txtMessage.Focus();
            LoadChatsToMenu();
            ApplyMenuTheme(isDarkTheme);


        }

        private void txtMessage_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnSend.PerformClick();
            }
        }

        private void ChatForm_Resize(object sender, EventArgs e)
        {
            rtbChat.Location = new Point(0, 31);
            CenterPanelAndLabel();
        }

        private void panel1_Resize(object sender, EventArgs e)
        {
            CenterPanelAndLabel();
        }

        private void LoadSavedChats()
        {
            string chatFolder = Path.Combine(Application.StartupPath, "Chats");
            if (!Directory.Exists(chatFolder))
                Directory.CreateDirectory(chatFolder);

            // پاک کردن زیرمنوهای قبلی
            loadChatToolStripMenuItem1.DropDownItems.Clear();

            // فقط فایل‌های JSON
            string[] files = Directory.GetFiles(chatFolder, "*.json");
            foreach (string file in files)
            {
                string chatName = Path.GetFileNameWithoutExtension(file);
                ToolStripMenuItem item = new ToolStripMenuItem(chatName);
                item.Click += ChatMenuItem_Click; // اضافه کردن رویداد کلیک
                loadChatToolStripMenuItem1.DropDownItems.Add(item);
            }
        }

        private void ChatMenuItem_Click(object sender, EventArgs e)
        {
            if (sender is not ToolStripMenuItem item) return;

            // مسیر فایل JSON مربوط به چت
            string chatFile = Path.Combine(Application.StartupPath, "Chats", item.Text + ".json");

            if (!File.Exists(chatFile)) return;

            // پاک کردن RichTextBox و chatHistory برای بارگذاری چت جدید
            rtbChat.Clear();
            chatHistory.Clear();

            try
            {
                // خواندن فایل JSON و تبدیل به لیست ChatMessage
                string json = File.ReadAllText(chatFile, Encoding.UTF8);
                var messages = JsonSerializer.Deserialize<List<ChatMessage>>(json);

                if (messages != null)
                {
                    foreach (var msg in messages)
                    {
                        if (msg.role == "user")
                            AppendMessage("You", msg.content, msg.timestamp, msg.pinned);      // راست‌چین
                        else if (msg.role == "assistant")
                            AppendMessage("Bot", msg.content, msg.timestamp, msg.pinned);      // چپ‌چین

                        chatHistory.Add(msg); // اضافه کردن به chatHistory
                    }
                }
            }
            catch
            {
                MessageBox.Show("Failed to load chat.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // نمایش آخرین پیام
            rtbChat.ScrollToCaret();
        }
        private void LoadChatsToMenu()
        {
            loadChatToolStripMenuItem1.DropDownItems.Clear();

            string chatDir = Path.Combine(Application.StartupPath, "Chats");
            if (!Directory.Exists(chatDir)) return;

            var files = Directory.GetFiles(chatDir, "*.json");

            foreach (var file in files)
            {
                string chatName = Path.GetFileNameWithoutExtension(file);

                // ⛔ اگر به Loaded رسید، فقط همین فایل رد شود (نه کل تابع)
                if (chatName.Contains("(Loaded)"))
                    continue;

                List<ChatMessage> messages;
                try
                {
                    messages = JsonSerializer.Deserialize<List<ChatMessage>>(File.ReadAllText(file));
                }
                catch
                {
                    // فایل خراب/ناقص است، از منو صرف‌نظر کن
                    continue;
                }

                if (messages == null || messages.Count == 0)
                    continue;

                bool isPinned = messages.Any(m => m.pinned);

                ToolStripMenuItem chatItem = CreateChatMenuItem(chatName, isPinned);

                if (isPinned)
                    loadChatToolStripMenuItem1.DropDownItems.Insert(0, chatItem);
                else
                    loadChatToolStripMenuItem1.DropDownItems.Add(chatItem);
            }
        }


        private ToolStripMenuItem CreateChatMenuItem(string chatName, bool isPinned)
        {
            ToolStripMenuItem chatItem = new ToolStripMenuItem(isPinned ? "📌 " + chatName : chatName);

            if (isDarkTheme == true)
            {
                chatItem.BackColor = Color.FromArgb(45, 45, 45);
                chatItem.ForeColor = Color.White;
            }
            else
            {
                chatItem.ForeColor = Color.Black;
                chatItem.BackColor = Color.White;
            }
            // زیرمنوی Load
            ToolStripMenuItem loadItem = new ToolStripMenuItem("Load");
            loadItem.Click += (s, e) => LoadChat(chatName);

            // زیرمنوی Delete
            ToolStripMenuItem deleteItem = new ToolStripMenuItem("Delete");
            deleteItem.ForeColor = Color.Red;
            deleteItem.Click += (s, e) => DeleteChat(chatName, chatItem);

            // زیرمنوی Rename
            ToolStripMenuItem renameItem = new ToolStripMenuItem("Rename");
            renameItem.Click += (s, e) => RenameChat(chatName);

            // زیرمنوی Pin/Unpin
            ToolStripMenuItem pinItem = new ToolStripMenuItem(isPinned ? "Unpin" : "Pin");
            pinItem.ForeColor = Color.Blue;
            pinItem.Click += (s, e) =>
            {
                string filePath = Path.Combine(Application.StartupPath, "Chats", chatName + ".json");
                if (pinItem.Text == "Pin")
                {
                    PinChat(filePath);
                    chatItem.Text = "📌 " + chatName;
                    pinItem.Text = "Unpin";

                    // Move to top
                    loadChatToolStripMenuItem1.DropDownItems.Remove(chatItem);
                    loadChatToolStripMenuItem1.DropDownItems.Insert(0, chatItem);
                }
                else
                {
                    UnpinChat(filePath);
                    chatItem.Text = chatName;
                    pinItem.Text = "Pin";

                    // Move to bottom
                    loadChatToolStripMenuItem1.DropDownItems.Remove(chatItem);
                    loadChatToolStripMenuItem1.DropDownItems.Add(chatItem);
                }
            };

            // اضافه کردن همه زیرمنوها به chatItem
            chatItem.DropDownItems.Add(loadItem);
            chatItem.DropDownItems.Add(pinItem);
            chatItem.DropDownItems.Add(renameItem);
            chatItem.DropDownItems.Add(deleteItem);

            ApplyMenuTheme(isDarkTheme);
            return chatItem;
        }

        private void PinChat(string chatFilePath)
        {
            if (!File.Exists(chatFilePath)) return;

            var messages = JsonSerializer.Deserialize<List<ChatMessage>>(File.ReadAllText(chatFilePath));
            if (messages == null) return;

            foreach (var msg in messages)
                msg.pinned = true;

            File.WriteAllText(chatFilePath, JsonSerializer.Serialize(messages, new JsonSerializerOptions { WriteIndented = true }));
        }

        private void UnpinChat(string chatFilePath)
        {
            if (!File.Exists(chatFilePath)) return;

            var messages = JsonSerializer.Deserialize<List<ChatMessage>>(File.ReadAllText(chatFilePath));
            if (messages == null) return;

            foreach (var msg in messages)
                msg.pinned = false;

            File.WriteAllText(chatFilePath, JsonSerializer.Serialize(messages, new JsonSerializerOptions { WriteIndented = true }));
        }


        private void LoadChat(string chatName)
        {
            string chatsDir = Path.Combine(Application.StartupPath, "Chats");
            string originalPath = Path.Combine(chatsDir, chatName + ".json");

            if (!File.Exists(originalPath)) return;

            // بارگذاری فایل
            string json = File.ReadAllText(originalPath, Encoding.UTF8);
            var messages = JsonSerializer.Deserialize<List<ChatMessage>>(json);

            rtbChat.Clear();
            chatHistory.Clear();

            foreach (var msg in messages)
            {
                string displayContent = msg.content;
                if (msg.pinned)
                    displayContent = "📌 " + displayContent;

                if (msg.role == "user")
                    AppendMessage("You", displayContent, msg.timestamp);
                else if (msg.role == "assistant")
                    AppendMessage("Bot", displayContent, msg.timestamp);

                chatHistory.Add(msg);
            }

            rtbChat.ScrollToCaret();

            // آپدیت منوی چت: فقط Loaded روی چت فعلی، بقیه پاک شود
            foreach (ToolStripMenuItem item in loadChatToolStripMenuItem1.DropDownItems)
            {
                string baseName = Regex.Replace(item.Text, @" \((Loaded)\)$", "");
                if (baseName == chatName)
                    item.Text = chatName + " (Loaded)";
                else
                    item.Text = baseName;
            }

            // ذخیره نام آخرین چت بارگذاری شده
            lastLoadedChatOriginalName = chatName;
            currentChatFilePath = originalPath;
        }



        private void AutoSaveCurrentChat()
        {
            if (chatHistory.Count <= 1) return;

            var firstUser = chatHistory.FirstOrDefault(x => x.role == "user");
            if (firstUser == null) return;

            var options = new JsonSerializerOptions { WriteIndented = true };
            string chatsDirectory = Path.Combine(Application.StartupPath, "Chats");
            if (!Directory.Exists(chatsDirectory))
                Directory.CreateDirectory(chatsDirectory);

            // اگر مسیر فایل فعلی معتبر و موجود است، روی همان ذخیره شود
            if (!string.IsNullOrEmpty(currentChatFilePath) && File.Exists(currentChatFilePath))
            {
                File.WriteAllText(currentChatFilePath,
                    JsonSerializer.Serialize(chatHistory, options),
                    Encoding.UTF8
                );
                return;
            }

            // در غیر این صورت نام امن بساز و ذخیره کن
            string safeName = string.Concat(
                firstUser.content.Take(50)
                .Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c)
            );
            safeName = SanitizeChatName(safeName);
            if (string.IsNullOrWhiteSpace(safeName))
                safeName = "Chat";

            string baseFilePath = Path.Combine(chatsDirectory, safeName + ".json");

            var existingFiles = Directory.GetFiles(chatsDirectory, "*.json")
                                         .Select(f => Path.GetFileName(f))
                                         .ToList();

            string fileName = Path.GetFileName(baseFilePath);
            int counter = 1;

            while (existingFiles.Contains(fileName))
            {
                fileName = $"{safeName} ({counter}).json";
                counter++;
            }

            currentChatFilePath = Path.Combine(chatsDirectory, fileName);

            // اضافه کردن به منو
            if (!loadChatToolStripMenuItem1.DropDownItems
                .Cast<ToolStripItem>()
                .Any(item => GetBaseName(item.Text) == safeName))
            {
                ToolStripMenuItem chatItem = new ToolStripMenuItem(safeName);
                ToolStripMenuItem loadItem = new ToolStripMenuItem("Load");
                loadItem.Click += (s, e) => LoadChat(safeName);
                ToolStripMenuItem deleteItem = new ToolStripMenuItem("Delete");
                deleteItem.ForeColor = Color.Red;
                deleteItem.Click += (s, e) => DeleteChat(safeName, chatItem);
                ToolStripMenuItem renameItem = new ToolStripMenuItem("Rename");
                renameItem.Click += (s, e) => RenameChat(safeName);
                ToolStripMenuItem pinItem = new ToolStripMenuItem("Pin");
                pinItem.ForeColor = Color.Blue;
                chatItem.DropDownItems.Add(loadItem);
                chatItem.DropDownItems.Add(pinItem);
                chatItem.DropDownItems.Add(renameItem);
                chatItem.DropDownItems.Add(deleteItem);
                loadChatToolStripMenuItem1.DropDownItems.Add(chatItem);
            }

            ApplyMenuTheme(isDarkTheme);

            File.WriteAllText(currentChatFilePath,
                JsonSerializer.Serialize(chatHistory, options),
                Encoding.UTF8
            );
        }




        // گرفتن اسم پایه بدون عدد اضافی
        private string GetBaseName(string fileName)
        {
            string nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
            return Regex.Replace(nameWithoutExt, @"\s\(\d+\)$", "");
        }


        private string currentLoadedChatName = null;


        private void DeleteChat(string chatName, ToolStripMenuItem chatItem)
        {
            var result = MessageBox.Show(
        $"Delete chat \"{chatName}\" ?",
        "Confirm Delete",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning
    );

            if (result != DialogResult.Yes) return;

            string chatFile = Path.Combine(Application.StartupPath, "Chats", chatName + ".json");
            if (File.Exists(chatFile))
                File.Delete(chatFile);

            // حذف از منو
            loadChatToolStripMenuItem1.DropDownItems.Remove(chatItem);

            // اگر همین چت باز است، خالی شود
            rtbChat.Clear();
            chatHistory.Clear();
            chatHistory.Add(new ChatMessage { role = "system", content = DefaultSystemPrompt, timestamp = DateTime.Now });

            LoadChatsToMenu();
        }



        private void clearChatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
        "Are you sure you want to delete the current chat?",
        "Clear Chat",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning
    );

            if (result == DialogResult.Yes)
            {
                rtbChat.Clear();
                chatHistory.Clear();
                chatHistory.Add(new ChatMessage
                {
                    role = "system",
                    content = DefaultSystemPrompt
                });
            }
        }

        private void deletALToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // نمایش هشدار قبل از حذف
            var result = MessageBox.Show(
                "Are you sure you want to delete all chats?",
                "Delete All Chats",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
                return;

            // مسیر پوشه Chats
            string chatsDirectory = Path.Combine(Application.StartupPath, "Chats");

            if (Directory.Exists(chatsDirectory))
            {
                foreach (string file in Directory.GetFiles(chatsDirectory, "*.json"))
                {
                    File.Delete(file);
                }
            }

            // ریست مسیر فایل فعلی
            currentChatFilePath = null;

            // پاک کردن زیرمنوهای قبلی Load Chat
            loadChatToolStripMenuItem1.DropDownItems.Clear();

            // بارگذاری دوباره منو (خالی)
            LoadChatsToMenu();

            // اگر چتی باز است، آن را خالی کن
            rtbChat.Clear();
            chatHistory.Clear();
            chatHistory.Add(new ChatMessage
            {
                role = "system",
                content = DefaultSystemPrompt,
                timestamp = DateTime.Now
            });
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Properties.Settings.Default.Language == "en")
                MessageBox.Show(
        "Neura\nVersion 1.0\nDeveloper: ABiLi696\n" +
        "Email : mr.abili696@gmail.com\n\n" +
        "A desktop chat assistant using OpenAI API.",
        "About Neura",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information
    );

            else if (Properties.Settings.Default.Language == "fa")
                MessageBox.Show(
    "Neura\n" +
    "نسخه ۱.۰\n" +
    "توسعه‌دهنده: ABiLi696\n" +
    "ایمیل : mr.abili696@gmail.com\n\n" +
    "open.ai یک دستیار چت دسکتاپ مبتنی هوش مصنوعی ",
    " Neura درباره",
    MessageBoxButtons.OK,
    MessageBoxIcon.Information
);
        }

        private void getAPIToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Properties.Settings.Default.Language == "en")
                MessageBox.Show(
            "To use this application, you need a free Groq API Key (no credit card required).\n" +
            "Please visit the following link to get your API Key:\n" +
            "https://console.groq.com/keys\n\n" +
            "After generating the key, enter it in the login form of this program.",
            "Get API Key",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        );
            else
                MessageBox.Show(
    "برای استفاده از این برنامه، به یک کلید API رایگان از Groq نیاز دارید (بدون نیاز به کارت بانکی)\n\n" +
    "لطفاً برای دریافت کلید خود به لینک زیر مراجعه کنید\n" +
    "https://console.groq.com/keys\n\n" +
    "پس از ایجاد کلید، آن را در فرم ورود برنامه وارد کنید",
    "API دریافت کلید ",
    MessageBoxButtons.OK,
    MessageBoxIcon.Information
);

        }


        private void SaveChatToFile()
        {
            if (chatHistory.Count == 0)
            {
                MessageBox.Show("No chat to save.");
                return;
            }

            string folder = Path.Combine(Application.StartupPath, "Chats");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            // اسم فایل از اولین پیام کاربر (50 کاراکتر اول)
            string firstUserMessage = chatHistory.FirstOrDefault(c => c.role == "user")?.content ?? "Chat";
            string fileName = firstUserMessage.Length > 50 ? firstUserMessage.Substring(0, 50) : firstUserMessage;
            fileName = MakeValidFileName(fileName); // حذف کاراکترهای نامعتبر برای فایل

            // جمع کردن کل متن چت به‌صورت خوانا: فرستنده + ساعت + متن
            StringBuilder contentBuilder = new StringBuilder();
            foreach (var entry in chatHistory)
            {
                if (entry.role == "system")
                    continue; // system prompt توی فایل خروجی لازم نیست

                string sender = entry.role == "user" ? "You" : "Bot";
                string timeStr = entry.timestamp.ToString("yyyy-MM-dd HH:mm");

                contentBuilder.AppendLine($"[{timeStr}] {sender}:");
                contentBuilder.AppendLine(entry.content);
                contentBuilder.AppendLine(); // خط خالی بین پیام‌ها
            }
            string content = contentBuilder.ToString().Trim();

            // مسیر نهایی فایل (با بررسی overwrite یا تغییر اسم)
            string path = GetUniqueFilePath(folder, fileName, content);

            File.WriteAllText(path, content, Encoding.UTF8);

            MessageBox.Show($"Chat has been saved to:\n{path}", "Save Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private string GetUniqueFilePath(string folder, string fileName, string content)
        {
            string path = Path.Combine(folder, fileName + ".txt");

            if (File.Exists(path))
            {
                string existingContent = File.ReadAllText(path, Encoding.UTF8);

                if (existingContent == content)
                {
                    // محتوا یکی است → overwrite
                    return path;
                }
                else
                {
                    // محتوا متفاوت است → اسم جدید بساز
                    int counter = 1;
                    string newPath;
                    do
                    {
                        newPath = Path.Combine(folder, $"{fileName}_{counter}.txt");
                        counter++;
                    } while (File.Exists(newPath));
                    return newPath;
                }
            }
            return path; // فایل موجود نیست → مسیر اصلی
        }



        // تابع کمکی برای اسم فایل معتبر
        private string MakeValidFileName(string name)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            return name;
        }

        // تابع کمکی برای مسیر فایل با بررسی overwrite یا تغییر اسم



        /// <summary>
        /// حذف کاراکترهای غیرمجاز سیستم فایل و مسیرهای خطرناک (مثل "..") از نام چت.
        /// </summary>
        private static string SanitizeChatName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return name;

            foreach (char c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');

            // جلوگیری از path traversal (../, ..\)
            name = name.Replace("..", "_");

            return name.Trim();
        }

        private void RenameChat(string oldFileName)
        {
            string chatsDirectory = Path.Combine(Application.StartupPath, "Chats");
            string oldFilePath = Path.Combine(chatsDirectory, oldFileName + ".json");

            // نمایش InputBox ساده
            string newName = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter new chat name:",
                "Rename Chat",
                oldFileName);

            if (string.IsNullOrWhiteSpace(newName))
                return; // لغو

            newName = SanitizeChatName(newName);

            if (string.IsNullOrWhiteSpace(newName) || newName == oldFileName)
                return; // بعد از sanitize خالی شد یا همان اسم قبلی

            string newFilePath = Path.Combine(chatsDirectory, newName + ".json");

            if (File.Exists(newFilePath))
            {
                MessageBox.Show("A chat with this name already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // تغییر اسم فایل
                File.Move(oldFilePath, newFilePath);
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Failed to rename chat: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // منوها رو آپدیت کن
            LoadChatsToMenu();
        }

        private void saveChatAstxtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveChatToFile();
        }
        private void darkToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            darkToolStripMenuItem.Checked = true;
            lightToolStripMenuItem.Checked = false;
            ApplyTheme(true);
            ApplyMenuTheme(true);
            RefreshTimeFonts();
        }

        private void lightToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            lightToolStripMenuItem.Checked = true;
            darkToolStripMenuItem.Checked = false;
            ApplyTheme(false);
            ApplyMenuTheme(false);
            RefreshTimeFonts();

        }

        private void changeFontToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            using (FontDialog fontDialog = new FontDialog())
            {
                fontDialog.Font = rtbChat.Font;
                if (fontDialog.ShowDialog() == DialogResult.OK)
                {
                    rtbChat.Font = fontDialog.Font; // تغییر فونت کل متن
                    RefreshTimeFonts();             // دوباره فونت ساعت‌ها رو کوچیک کن
                }
            }

        }

        private void englishToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ApplyLanguage("en");
            SaveLanguage("en");

        }

        private void persianToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ApplyLanguage("fa");
            SaveLanguage("fa");
        }

        private void rtbChat_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right) return;

            ContextMenuStrip cms = new ContextMenuStrip();

            if (!string.IsNullOrWhiteSpace(rtbChat.SelectedText))
            {
                // فقط متن انتخاب شده
                cms.Items.Add("Copy Selected Text").Click += (s, ev) =>
                {
                    Clipboard.SetText(rtbChat.SelectedText);
                };
            }
            else if (!string.IsNullOrWhiteSpace(rtbChat.Text))
            {
                // کل متن
                cms.Items.Add("Copy All").Click += (s, ev) =>
                {
                    string text = rtbChat.Text;

                    // حذف همه ساعت‌ها
                    text = System.Text.RegularExpressions.Regex.Replace(text, "<\\d{2}:\\d{2}>", "").Trim();

                    Clipboard.SetText(text);
                };
            }

            if (cms.Items.Count > 0)
                cms.Show(rtbChat, e.Location);
        }

        private Color defaultColor;


        private void fileToolStripMenuItem_DropDownOpened(object sender, EventArgs e)
        {
            ToolStripMenuItem clickedItem = sender as ToolStripMenuItem;

            defaultColor = clickedItem.ForeColor;

            if (clickedItem != null)
            {
                clickedItem.ForeColor = Color.Black;
            }
        }

        private void fileToolStripMenuItem_DropDownClosed(object sender, EventArgs e)
        {
            ToolStripMenuItem item = sender as ToolStripMenuItem;
            if (item != null && item.ForeColor == Color.Black)
            {
                item.ForeColor = defaultColor;
            }
        }

        private void highlightToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            ToolStripMenuItem clickedItem = sender as ToolStripMenuItem;
            if (clickedItem == null) return;

            if (rtbChat.SelectionLength == 0)
            {
                if (Properties.Settings.Default.Language == "en")
                {
                    MessageBox.Show("Please select some text to highlight.", "Highlight", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                else
                {
                    MessageBox.Show("لطفاً متنی را انتخاب کنید تا هایلایت شود.", "Highlight", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            Color selectedColor;
            switch (clickedItem.Text)
            {
                case "Red": selectedColor = Color.Red; break;
                case "Yellow": selectedColor = Color.Yellow; break;
                case "Blue": selectedColor = Color.Blue; break;
                case "Orange": selectedColor = Color.Orange; break;
                case "Pink": selectedColor = Color.Pink; break;
                default: selectedColor = Color.Yellow; break;
            }

            // Toggle: اگر متن انتخاب شده همون رنگ داشت → پاک شود
            if (rtbChat.SelectionBackColor == selectedColor)
                rtbChat.SelectionBackColor = rtbChat.BackColor;
            else
                rtbChat.SelectionBackColor = selectedColor;
        }

        private void highlightToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (rtbChat.SelectionBackColor == Color.White)
                rtbChat.SelectionBackColor = rtbChat.BackColor;
        }

        public int selectedlenght = 0;
        private void unhighlightToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (rtbChat.SelectionLength == 0)
            {
                if (Properties.Settings.Default.Language == "en")
                {
                    MessageBox.Show("Please select some text to remove the highlight.",
                "Unhighlight", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }
                else
                {
                    MessageBox.Show("لطفاً متنی را انتخاب کنید تا هایلایت آن برداشته شود.",
                "Unhighlight", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            rtbChat.SelectionBackColor = rtbChat.BackColor;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void RemoveLoadedTagFromChats()
        {
            string chatsDirectory = Path.Combine(Application.StartupPath, "Chats");
            if (!Directory.Exists(chatsDirectory)) return;

            var loadedFiles = Directory.GetFiles(chatsDirectory, "* (Loaded).json");

            foreach (var file in loadedFiles)
            {
                string fileName = Path.GetFileName(file);

                // حذف (Loaded)
                string newFileName = fileName.Replace(" (Loaded)", "");

                string newPath = Path.Combine(chatsDirectory, newFileName);

                // اگر فایل مقصد وجود نداشت، rename کن
                if (!File.Exists(newPath))
                {
                    File.Move(file, newPath);
                }
            }
        }
    }
}