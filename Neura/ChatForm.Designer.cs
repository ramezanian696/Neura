
namespace Neura
{
    partial class ChatForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChatForm));
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            newChatToolStripMenuItem = new ToolStripMenuItem();
            loadChatToolStripMenuItem1 = new ToolStripMenuItem();
            refreshListToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem5 = new ToolStripSeparator();
            saveChatAstxtToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripSeparator();
            deleteAllToolStripMenuItem = new ToolStripMenuItem();
            deleteApiKeyToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            exitToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            clearChatToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem4 = new ToolStripSeparator();
            highlightToolStripMenuItem = new ToolStripMenuItem();
            unhighlightToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripSeparator();
            yellowToolStripMenuItem = new ToolStripMenuItem();
            orangeToolStripMenuItem = new ToolStripMenuItem();
            blueToolStripMenuItem = new ToolStripMenuItem();
            redToolStripMenuItem = new ToolStripMenuItem();
            pinkToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            howToGetAPIToolStripMenuItem = new ToolStripMenuItem();
            settingsToolStripMenuItem = new ToolStripMenuItem();
            languageToolStripMenuItem = new ToolStripMenuItem();
            englishToolStripMenuItem = new ToolStripMenuItem();
            persianToolStripMenuItem = new ToolStripMenuItem();
            themeToolStripMenuItem = new ToolStripMenuItem();
            darkToolStripMenuItem = new ToolStripMenuItem();
            lightToolStripMenuItem = new ToolStripMenuItem();
            changeFontToolStripMenuItem = new ToolStripMenuItem();
            rtbChat = new RichTextBox();
            txtMessage = new TextBox();
            panel1 = new Panel();
            panel2 = new Panel();
            btnSend = new Button();
            progressBar1 = new ProgressBar();
            panel3 = new Panel();
            menuStrip1.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.FromArgb(45, 45, 45);
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, editToolStripMenuItem, helpToolStripMenuItem, settingsToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(673, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newChatToolStripMenuItem, loadChatToolStripMenuItem1, refreshListToolStripMenuItem, toolStripMenuItem5, saveChatAstxtToolStripMenuItem, toolStripMenuItem2, deleteAllToolStripMenuItem, deleteApiKeyToolStripMenuItem, toolStripMenuItem1, exitToolStripMenuItem });
            fileToolStripMenuItem.ForeColor = Color.White;
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(46, 24);
            fileToolStripMenuItem.Text = "File";
            fileToolStripMenuItem.DropDownClosed += fileToolStripMenuItem_DropDownClosed;
            fileToolStripMenuItem.DropDownOpened += fileToolStripMenuItem_DropDownOpened;
            // 
            // newChatToolStripMenuItem
            // 
            newChatToolStripMenuItem.Name = "newChatToolStripMenuItem";
            newChatToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            newChatToolStripMenuItem.Size = new Size(222, 26);
            newChatToolStripMenuItem.Text = "New Chat";
            newChatToolStripMenuItem.Click += newChatToolStripMenuItem_Click;
            // 
            // loadChatToolStripMenuItem1
            // 
            loadChatToolStripMenuItem1.Name = "loadChatToolStripMenuItem1";
            loadChatToolStripMenuItem1.ShortcutKeys = Keys.Control | Keys.L;
            loadChatToolStripMenuItem1.Size = new Size(222, 26);
            loadChatToolStripMenuItem1.Text = "Load Chat";
            // 
            // refreshListToolStripMenuItem
            // 
            refreshListToolStripMenuItem.Name = "refreshListToolStripMenuItem";
            refreshListToolStripMenuItem.Size = new Size(222, 26);
            refreshListToolStripMenuItem.Text = "Refresh List";
            // 
            // toolStripMenuItem5
            // 
            toolStripMenuItem5.Name = "toolStripMenuItem5";
            toolStripMenuItem5.Size = new Size(219, 6);
            // 
            // saveChatAstxtToolStripMenuItem
            // 
            saveChatAstxtToolStripMenuItem.Name = "saveChatAstxtToolStripMenuItem";
            saveChatAstxtToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            saveChatAstxtToolStripMenuItem.Size = new Size(222, 26);
            saveChatAstxtToolStripMenuItem.Text = "Export Chat";
            saveChatAstxtToolStripMenuItem.Click += saveChatAstxtToolStripMenuItem_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Alignment = ToolStripItemAlignment.Right;
            toolStripMenuItem2.AutoSize = false;
            toolStripMenuItem2.BackColor = SystemColors.ActiveCaptionText;
            toolStripMenuItem2.ForeColor = SystemColors.ActiveCaptionText;
            toolStripMenuItem2.MergeAction = MergeAction.Remove;
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Overflow = ToolStripItemOverflow.Always;
            toolStripMenuItem2.RightToLeft = RightToLeft.Yes;
            toolStripMenuItem2.Size = new Size(219, 6);
            // 
            // deleteAllToolStripMenuItem
            // 
            deleteAllToolStripMenuItem.Name = "deleteAllToolStripMenuItem";
            deleteAllToolStripMenuItem.Size = new Size(222, 26);
            deleteAllToolStripMenuItem.Text = "Delet all saved chat";
            deleteAllToolStripMenuItem.Click += deletALToolStripMenuItem_Click;
            // 
            // deleteApiKeyToolStripMenuItem
            // 
            deleteApiKeyToolStripMenuItem.Name = "deleteApiKeyToolStripMenuItem";
            deleteApiKeyToolStripMenuItem.Size = new Size(222, 26);
            deleteApiKeyToolStripMenuItem.Text = "Delete API &Key";
            deleteApiKeyToolStripMenuItem.Click += deleteAPIKeyToolStripMenuItem_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(219, 6);
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.ShortcutKeys = Keys.Alt | Keys.F4;
            exitToolStripMenuItem.Size = new Size(222, 26);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { clearChatToolStripMenuItem, toolStripMenuItem4, highlightToolStripMenuItem });
            editToolStripMenuItem.ForeColor = Color.White;
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(49, 24);
            editToolStripMenuItem.Text = "Edit";
            editToolStripMenuItem.DropDownClosed += fileToolStripMenuItem_DropDownClosed;
            editToolStripMenuItem.DropDownOpened += fileToolStripMenuItem_DropDownOpened;
            // 
            // clearChatToolStripMenuItem
            // 
            clearChatToolStripMenuItem.Name = "clearChatToolStripMenuItem";
            clearChatToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.Delete;
            clearChatToolStripMenuItem.Size = new Size(265, 26);
            clearChatToolStripMenuItem.Text = "Clear Chat";
            clearChatToolStripMenuItem.Click += clearChatToolStripMenuItem_Click;
            // 
            // toolStripMenuItem4
            // 
            toolStripMenuItem4.Name = "toolStripMenuItem4";
            toolStripMenuItem4.Size = new Size(262, 6);
            // 
            // highlightToolStripMenuItem
            // 
            highlightToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { unhighlightToolStripMenuItem, toolStripMenuItem3, yellowToolStripMenuItem, orangeToolStripMenuItem, blueToolStripMenuItem, redToolStripMenuItem, pinkToolStripMenuItem });
            highlightToolStripMenuItem.Name = "highlightToolStripMenuItem";
            highlightToolStripMenuItem.Size = new Size(265, 26);
            highlightToolStripMenuItem.Text = "Highlight";
            highlightToolStripMenuItem.Click += highlightToolStripMenuItem_Click;
            // 
            // unhighlightToolStripMenuItem
            // 
            unhighlightToolStripMenuItem.Name = "unhighlightToolStripMenuItem";
            unhighlightToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.H;
            unhighlightToolStripMenuItem.Size = new Size(262, 26);
            unhighlightToolStripMenuItem.Text = "Unhighlight";
            unhighlightToolStripMenuItem.Click += unhighlightToolStripMenuItem_Click;
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(259, 6);
            // 
            // yellowToolStripMenuItem
            // 
            yellowToolStripMenuItem.Name = "yellowToolStripMenuItem";
            yellowToolStripMenuItem.Size = new Size(262, 26);
            yellowToolStripMenuItem.Text = "Yellow ";
            yellowToolStripMenuItem.Click += highlightToolStripMenuItem_Click_1;
            // 
            // orangeToolStripMenuItem
            // 
            orangeToolStripMenuItem.Name = "orangeToolStripMenuItem";
            orangeToolStripMenuItem.Size = new Size(262, 26);
            orangeToolStripMenuItem.Text = "Orange";
            orangeToolStripMenuItem.Click += highlightToolStripMenuItem_Click_1;
            // 
            // blueToolStripMenuItem
            // 
            blueToolStripMenuItem.Name = "blueToolStripMenuItem";
            blueToolStripMenuItem.Size = new Size(262, 26);
            blueToolStripMenuItem.Text = "Blue";
            blueToolStripMenuItem.Click += highlightToolStripMenuItem_Click_1;
            // 
            // redToolStripMenuItem
            // 
            redToolStripMenuItem.Name = "redToolStripMenuItem";
            redToolStripMenuItem.Size = new Size(262, 26);
            redToolStripMenuItem.Text = "Red";
            redToolStripMenuItem.Click += highlightToolStripMenuItem_Click_1;
            // 
            // pinkToolStripMenuItem
            // 
            pinkToolStripMenuItem.Name = "pinkToolStripMenuItem";
            pinkToolStripMenuItem.Size = new Size(262, 26);
            pinkToolStripMenuItem.Text = "Pink";
            pinkToolStripMenuItem.Click += highlightToolStripMenuItem_Click_1;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aboutToolStripMenuItem, howToGetAPIToolStripMenuItem });
            helpToolStripMenuItem.ForeColor = Color.White;
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(55, 24);
            helpToolStripMenuItem.Text = "Help";
            helpToolStripMenuItem.DropDownClosed += fileToolStripMenuItem_DropDownClosed;
            helpToolStripMenuItem.DropDownOpened += fileToolStripMenuItem_DropDownOpened;
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(229, 26);
            aboutToolStripMenuItem.Text = "About";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            // 
            // howToGetAPIToolStripMenuItem
            // 
            howToGetAPIToolStripMenuItem.Name = "howToGetAPIToolStripMenuItem";
            howToGetAPIToolStripMenuItem.Size = new Size(229, 26);
            howToGetAPIToolStripMenuItem.Text = "How to Get API Key?";
            howToGetAPIToolStripMenuItem.Click += getAPIToolStripMenuItem_Click;
            // 
            // settingsToolStripMenuItem
            // 
            settingsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { languageToolStripMenuItem, themeToolStripMenuItem, changeFontToolStripMenuItem });
            settingsToolStripMenuItem.ForeColor = Color.White;
            settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            settingsToolStripMenuItem.Size = new Size(76, 24);
            settingsToolStripMenuItem.Text = "Settings";
            settingsToolStripMenuItem.DropDownClosed += fileToolStripMenuItem_DropDownClosed;
            settingsToolStripMenuItem.DropDownOpened += fileToolStripMenuItem_DropDownOpened;
            // 
            // languageToolStripMenuItem
            // 
            languageToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { englishToolStripMenuItem, persianToolStripMenuItem });
            languageToolStripMenuItem.Name = "languageToolStripMenuItem";
            languageToolStripMenuItem.Size = new Size(224, 26);
            languageToolStripMenuItem.Text = "Language";
            // 
            // englishToolStripMenuItem
            // 
            englishToolStripMenuItem.Checked = true;
            englishToolStripMenuItem.CheckState = CheckState.Checked;
            englishToolStripMenuItem.Name = "englishToolStripMenuItem";
            englishToolStripMenuItem.Size = new Size(139, 26);
            englishToolStripMenuItem.Text = "English";
            englishToolStripMenuItem.Click += englishToolStripMenuItem_Click;
            // 
            // persianToolStripMenuItem
            // 
            persianToolStripMenuItem.Name = "persianToolStripMenuItem";
            persianToolStripMenuItem.Size = new Size(139, 26);
            persianToolStripMenuItem.Text = "فارسی";
            persianToolStripMenuItem.Click += persianToolStripMenuItem_Click;
            // 
            // themeToolStripMenuItem
            // 
            themeToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { darkToolStripMenuItem, lightToolStripMenuItem });
            themeToolStripMenuItem.Name = "themeToolStripMenuItem";
            themeToolStripMenuItem.Size = new Size(224, 26);
            themeToolStripMenuItem.Text = "Theme";
            // 
            // darkToolStripMenuItem
            // 
            darkToolStripMenuItem.Checked = true;
            darkToolStripMenuItem.CheckState = CheckState.Checked;
            darkToolStripMenuItem.Name = "darkToolStripMenuItem";
            darkToolStripMenuItem.Size = new Size(125, 26);
            darkToolStripMenuItem.Text = "Dark";
            darkToolStripMenuItem.Click += darkToolStripMenuItem_Click_1;
            // 
            // lightToolStripMenuItem
            // 
            lightToolStripMenuItem.Name = "lightToolStripMenuItem";
            lightToolStripMenuItem.Size = new Size(125, 26);
            lightToolStripMenuItem.Text = "Light";
            lightToolStripMenuItem.Click += lightToolStripMenuItem_Click_1;
            // 
            // changeFontToolStripMenuItem
            // 
            changeFontToolStripMenuItem.Name = "changeFontToolStripMenuItem";
            changeFontToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.F;
            changeFontToolStripMenuItem.Size = new Size(224, 26);
            changeFontToolStripMenuItem.Text = "Change Font";
            changeFontToolStripMenuItem.Click += changeFontToolStripMenuItem_Click_1;
            // 
            // rtbChat
            // 
            rtbChat.BackColor = Color.FromArgb(30, 30, 30);
            rtbChat.BorderStyle = BorderStyle.None;
            rtbChat.Dock = DockStyle.Fill;
            rtbChat.Font = new Font("IRANYekan", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbChat.ForeColor = Color.Transparent;
            rtbChat.Location = new Point(0, 31);
            rtbChat.Name = "rtbChat";
            rtbChat.ReadOnly = true;
            rtbChat.Size = new Size(673, 343);
            rtbChat.TabIndex = 3;
            rtbChat.Text = "";
            rtbChat.MouseUp += rtbChat_MouseUp;
            // 
            // txtMessage
            // 
            txtMessage.BackColor = Color.FromArgb(30, 30, 30);
            txtMessage.Cursor = Cursors.IBeam;
            txtMessage.Font = new Font("IRANYekan", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMessage.ForeColor = Color.White;
            txtMessage.Location = new Point(0, 5);
            txtMessage.Multiline = true;
            txtMessage.Name = "txtMessage";
            txtMessage.PlaceholderText = "Ask anything";
            txtMessage.Size = new Size(333, 42);
            txtMessage.TabIndex = 2;
            txtMessage.KeyDown += txtMessage_KeyDown_1;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(30, 30, 30);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 374);
            panel1.Name = "panel1";
            panel1.Size = new Size(673, 70);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            panel1.Resize += panel1_Resize;
            // 
            // panel2
            // 
            panel2.Controls.Add(txtMessage);
            panel2.Controls.Add(btnSend);
            panel2.Location = new Point(117, 11);
            panel2.Name = "panel2";
            panel2.Size = new Size(419, 55);
            panel2.TabIndex = 4;
            // 
            // btnSend
            // 
            btnSend.BackColor = Color.Gray;
            btnSend.BackgroundImageLayout = ImageLayout.Zoom;
            btnSend.FlatStyle = FlatStyle.Popup;
            btnSend.Font = new Font("IRANYekan", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSend.ForeColor = Color.White;
            btnSend.ImageAlign = ContentAlignment.BottomRight;
            btnSend.Location = new Point(339, 5);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(71, 42);
            btnSend.TabIndex = 1;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += BtnSend_Click;
            // 
            // progressBar1
            // 
            progressBar1.Dock = DockStyle.Top;
            progressBar1.Location = new Point(0, 31);
            progressBar1.MarqueeAnimationSpeed = 1;
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(673, 2);
            progressBar1.Step = 2;
            progressBar1.Style = ProgressBarStyle.Marquee;
            progressBar1.TabIndex = 104;
            progressBar1.UseWaitCursor = true;
            // 
            // panel3
            // 
            panel3.AutoScroll = true;
            panel3.BackColor = Color.Navy;
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 28);
            panel3.Name = "panel3";
            panel3.Size = new Size(673, 3);
            panel3.TabIndex = 103;
            // 
            // ChatForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(673, 444);
            Controls.Add(progressBar1);
            Controls.Add(rtbChat);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);
            ForeColor = SystemColors.InactiveCaptionText;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Name = "ChatForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Neura";
            FormClosing += ChatForm_FormClosing;
            Load += ChatForm_Load;
            Resize += ChatForm_Resize;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            
        }
        private void ChatForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!string.IsNullOrEmpty(lastLoadedChatOriginalName))
            {
                string chatsDir = Path.Combine(Application.StartupPath, "Chats");
                string loadedPath = Path.Combine(chatsDir, lastLoadedChatOriginalName + " (Loaded).json");
                string originalPath = Path.Combine(chatsDir, lastLoadedChatOriginalName + ".json");

                if (File.Exists(loadedPath))
                    File.Move(loadedPath, originalPath, true);
            }
            AutoSaveCurrentChat(); // فقط اینجا ذخیره کن قبل از بستن فرم
            Application.Exit();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem deleteApiKeyToolStripMenuItem;
        private RichTextBox rtbChat;
        private TextBox txtMessage;
        private ToolStripMenuItem newChatToolStripMenuItem;
        private ToolStripMenuItem loadChatToolStripMenuItem1;
        private ToolStripMenuItem editToolStripMenuItem;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private ToolStripMenuItem clearChatToolStripMenuItem;
        private ToolStripMenuItem deleteAllToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStripMenuItem howToGetAPIToolStripMenuItem;
        private ToolStripMenuItem saveChatAstxtToolStripMenuItem;
        private ToolStripMenuItem settingsToolStripMenuItem;
        private ToolStripMenuItem languageToolStripMenuItem;
        private ToolStripMenuItem themeToolStripMenuItem;
        private ToolStripMenuItem darkToolStripMenuItem;
        private ToolStripMenuItem lightToolStripMenuItem;
        private ToolStripMenuItem changeFontToolStripMenuItem;
        private ToolStripMenuItem englishToolStripMenuItem;
        private ToolStripMenuItem persianToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem2;
        private Button btnSend;
        private ProgressBar progressBar1;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem highlightToolStripMenuItem;
        private ToolStripMenuItem yellowToolStripMenuItem;
        private ToolStripMenuItem orangeToolStripMenuItem;
        private ToolStripMenuItem blueToolStripMenuItem;
        private ToolStripMenuItem redToolStripMenuItem;
        private ToolStripMenuItem pinkToolStripMenuItem;
        private ToolStripMenuItem unhighlightToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem3;
        private ToolStripSeparator toolStripMenuItem4;
        private ToolStripMenuItem refreshListToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem5;
    }
}