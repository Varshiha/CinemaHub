namespace Cinema_Hub
{
    partial class LogInForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LogInForm));
            this.usernameTextBox = new System.Windows.Forms.TextBox();
            this.welcomeLabel = new System.Windows.Forms.Label();
            this.passwordTextBox = new System.Windows.Forms.TextBox();
            this.usernameLabel = new System.Windows.Forms.Label();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.createAccountButton = new System.Windows.Forms.Button();
            this.signInButton = new System.Windows.Forms.Button();
            this.invalidMessageLabel = new System.Windows.Forms.Label();
            this.loginPanel = new System.Windows.Forms.Panel();
            this.welcomeLanguageSelector = new Cinema_Hub.Localization.LanguageSelector();
            this.loginPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // usernameTextBox
            // 
            resources.ApplyResources(this.usernameTextBox, "usernameTextBox");
            this.usernameTextBox.Name = "usernameTextBox";
            // 
            // welcomeLabel
            // 
            resources.ApplyResources(this.welcomeLabel, "welcomeLabel");
            this.welcomeLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.welcomeLabel.Name = "welcomeLabel";
            // 
            // passwordTextBox
            // 
            resources.ApplyResources(this.passwordTextBox, "passwordTextBox");
            this.passwordTextBox.Name = "passwordTextBox";
            // 
            // usernameLabel
            // 
            resources.ApplyResources(this.usernameLabel, "usernameLabel");
            this.usernameLabel.ForeColor = System.Drawing.Color.White;
            this.usernameLabel.Name = "usernameLabel";
            // 
            // passwordLabel
            // 
            resources.ApplyResources(this.passwordLabel, "passwordLabel");
            this.passwordLabel.ForeColor = System.Drawing.Color.White;
            this.passwordLabel.Name = "passwordLabel";
            // 
            // createAccountButton
            // 
            resources.ApplyResources(this.createAccountButton, "createAccountButton");
            this.createAccountButton.BackColor = System.Drawing.Color.Teal;
            this.createAccountButton.ForeColor = System.Drawing.Color.White;
            this.createAccountButton.Name = "createAccountButton";
            this.createAccountButton.UseVisualStyleBackColor = false;
            this.createAccountButton.Click += new System.EventHandler(this.createAccountButton_Click);
            // 
            // signInButton
            // 
            resources.ApplyResources(this.signInButton, "signInButton");
            this.signInButton.BackColor = System.Drawing.Color.Teal;
            this.signInButton.ForeColor = System.Drawing.Color.White;
            this.signInButton.Name = "signInButton";
            this.signInButton.UseVisualStyleBackColor = false;
            this.signInButton.Click += new System.EventHandler(this.signInButton_Click);
            // 
            // invalidMessageLabel
            // 
            resources.ApplyResources(this.invalidMessageLabel, "invalidMessageLabel");
            this.invalidMessageLabel.ForeColor = System.Drawing.Color.Red;
            this.invalidMessageLabel.Name = "invalidMessageLabel";
            // 
            // loginPanel
            // 
            resources.ApplyResources(this.loginPanel, "loginPanel");
            this.loginPanel.Controls.Add(this.invalidMessageLabel);
            this.loginPanel.Controls.Add(this.signInButton);
            this.loginPanel.Controls.Add(this.createAccountButton);
            this.loginPanel.Controls.Add(this.passwordLabel);
            this.loginPanel.Controls.Add(this.usernameLabel);
            this.loginPanel.Controls.Add(this.passwordTextBox);
            this.loginPanel.Controls.Add(this.usernameTextBox);
            this.loginPanel.Controls.Add(this.welcomeLabel);
            this.loginPanel.Controls.Add(this.welcomeLanguageSelector);
            this.loginPanel.Name = "loginPanel";
            // 
            // welcomeLanguageSelector
            // 
            resources.ApplyResources(this.welcomeLanguageSelector, "welcomeLanguageSelector");
            this.welcomeLanguageSelector.Name = "welcomeLanguageSelector";
            // 
            // LogInForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.Controls.Add(this.loginPanel);
            this.Name = "LogInForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.loginPanel.ResumeLayout(false);
            this.loginPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Localization.LanguageSelector welcomeLanguageSelector;
        private System.Windows.Forms.TextBox usernameTextBox;
        private System.Windows.Forms.Label welcomeLabel;
        private System.Windows.Forms.TextBox passwordTextBox;
        private System.Windows.Forms.Label usernameLabel;
        private System.Windows.Forms.Label passwordLabel;
        private System.Windows.Forms.Button createAccountButton;
        private System.Windows.Forms.Button signInButton;
        private System.Windows.Forms.Label invalidMessageLabel;
        private System.Windows.Forms.Panel loginPanel;
    }
}