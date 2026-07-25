using System;
using System.Windows.Forms;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;


namespace Neura
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private async Task<bool> CheckApiKeyAsync(string apiKey)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", apiKey);

                    // درخواست بسیار سبک (لیست مدل‌ها) - از Groq (سازگار با OpenAI API)
                    HttpResponseMessage response =
                        await client.GetAsync("https://api.groq.com/openai/v1/models");

                    return response.IsSuccessStatusCode;
                }
            }
            catch
            {
                return false;
            }
        }


        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string key = txtApiKey.Text.Trim();
            if (string.IsNullOrEmpty(key))
            {
                MessageBox.Show("Please enter the API Key");
                return;
            }

            btnLogin.Enabled = false;

            bool isValid = await CheckApiKeyAsync(key);

            if (!isValid)
            {
                MessageBox.Show("API Key is invalid ❌", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnLogin.Enabled = true;
                return;
            }

            // معتبر بود
            Program.UserApiKey = key;
            ApiKeyManager.SaveApiKey(key);

            ChatForm chat = new ChatForm();
            chat.FormClosed += (s, args) => this.Close();
            chat.Show();
            this.Hide();
        }


        private void LoginForm_Load(object sender, EventArgs e)
        {
            string savedKey = ApiKeyManager.GetApiKey();
            if (!string.IsNullOrEmpty(savedKey))
            {
                Program.UserApiKey = savedKey;
                new ChatForm().Show();
                this.Hide();

            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(
        new System.Diagnostics.ProcessStartInfo
        {
            FileName = "https://console.groq.com/keys",
            UseShellExecute = true
        });
        }

        private void txtApiKey_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            string message = "To use this application, you need an API Key\r\n" +
    "Please visit the following link, create an API Key, and enter it into the application.\n\n\n\r" +
    "(API Key) برای استفاده از این برنامه، به یک کلید نیاز دارید\r\n" +
    " .لطفاً به لینک درج شده مراجعه کرده، یک کلید ایجاد کنید و آن را در برنامه وارد نمایید"
    ;

            MessageBox.Show(message, "API Key Required", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
    }
}