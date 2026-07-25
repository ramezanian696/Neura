namespace Neura
{
    partial class LoginForm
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
            txtApiKey = new TextBox();
            btnLogin = new Button();
            linkLabel1 = new LinkLabel();
            label1 = new Label();
            SuspendLayout();
            // 
            // txtApiKey
            // 
            txtApiKey.BackColor = Color.White;
            txtApiKey.BorderStyle = BorderStyle.None;
            txtApiKey.Font = new Font("IRANYekan", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtApiKey.ForeColor = SystemColors.ControlText;
            txtApiKey.Location = new Point(12, 12);
            txtApiKey.Multiline = true;
            txtApiKey.Name = "txtApiKey";
            txtApiKey.PlaceholderText = "Add Your API Key here";
            txtApiKey.Size = new Size(306, 42);
            txtApiKey.TabIndex = 0;
            txtApiKey.KeyDown += txtApiKey_KeyDown;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(128, 128, 255);
            btnLogin.FlatStyle = FlatStyle.System;
            btnLogin.Font = new Font("IRANYekan", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogin.Location = new Point(324, 12);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(84, 42);
            btnLogin.TabIndex = 1;
            btnLogin.Text = "Sumbit";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Font = new Font("IRANYekan", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            linkLabel1.Location = new Point(104, 103);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(211, 26);
            linkLabel1.TabIndex = 3;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Click here to make a API Key";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Cursor = Cursors.Hand;
            label1.Font = new Font("IRANYekan", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveBorder;
            label1.Location = new Point(12, 57);
            label1.Name = "label1";
            label1.Size = new Size(84, 26);
            label1.TabIndex = 4;
            label1.Text = "Help/راهنما";
            label1.Click += label1_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 30);
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(429, 132);
            Controls.Add(label1);
            Controls.Add(linkLabel1);
            Controls.Add(btnLogin);
            Controls.Add(txtApiKey);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add API Key";
            FormClosing += LoginForm_FormClosing;
            Load += LoginForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtApiKey;
        private Button btnLogin;
        private LinkLabel linkLabel1;
        private Label label1;
    }
}