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
            this.usernameTextBox = new System.Windows.Forms.TextBox();
            this.welcomeLabel = new System.Windows.Forms.Label();
            this.passwordTextBox = new System.Windows.Forms.TextBox();
            this.usernameLabel = new System.Windows.Forms.Label();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.signUpLabel = new System.Windows.Forms.Label();
            this.createAccountButton = new System.Windows.Forms.Button();
            this.signInButton = new System.Windows.Forms.Button();
            this.invalidMessageLabel = new System.Windows.Forms.Label();
            this.welcomeLanguageSelector = new Cinema_Hub.Localization.LanguageSelector();
            this.SuspendLayout();
            // 
            // usernameTextBox
            // 
            this.usernameTextBox.Location = new System.Drawing.Point(620, 238);
            this.usernameTextBox.Multiline = true;
            this.usernameTextBox.Name = "usernameTextBox";
            this.usernameTextBox.Size = new System.Drawing.Size(363, 67);
            this.usernameTextBox.TabIndex = 1;
            // 
            // welcomeLabel
            // 
            this.welcomeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 28.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.welcomeLabel.Location = new System.Drawing.Point(577, 43);
            this.welcomeLabel.Name = "welcomeLabel";
            this.welcomeLabel.Size = new System.Drawing.Size(440, 111);
            this.welcomeLabel.TabIndex = 2;
            this.welcomeLabel.Text = "WELCOME";
            // 
            // passwordTextBox
            // 
            this.passwordTextBox.Location = new System.Drawing.Point(620, 359);
            this.passwordTextBox.Multiline = true;
            this.passwordTextBox.Name = "passwordTextBox";
            this.passwordTextBox.PasswordChar = '*';
            this.passwordTextBox.Size = new System.Drawing.Size(363, 62);
            this.passwordTextBox.TabIndex = 3;
            // 
            // usernameLabel
            // 
            this.usernameLabel.AutoSize = true;
            this.usernameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.usernameLabel.Location = new System.Drawing.Point(312, 249);
            this.usernameLabel.Name = "usernameLabel";
            this.usernameLabel.Size = new System.Drawing.Size(273, 37);
            this.usernameLabel.TabIndex = 4;
            this.usernameLabel.Text = "Enter Username:";
            // 
            // passwordLabel
            // 
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passwordLabel.Location = new System.Drawing.Point(312, 372);
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Size = new System.Drawing.Size(267, 37);
            this.passwordLabel.TabIndex = 5;
            this.passwordLabel.Text = "Enter Password:";
            // 
            // signUpLabel
            // 
            this.signUpLabel.AutoSize = true;
            this.signUpLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.signUpLabel.Location = new System.Drawing.Point(522, 659);
            this.signUpLabel.Name = "signUpLabel";
            this.signUpLabel.Size = new System.Drawing.Size(531, 37);
            this.signUpLabel.TabIndex = 6;
            this.signUpLabel.Text = "Don\'t have an account? Sign up!!!";
            // 
            // createAccountButton
            // 
            this.createAccountButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.createAccountButton.Location = new System.Drawing.Point(666, 730);
            this.createAccountButton.Name = "createAccountButton";
            this.createAccountButton.Size = new System.Drawing.Size(278, 78);
            this.createAccountButton.TabIndex = 7;
            this.createAccountButton.Text = "Create Account";
            this.createAccountButton.UseVisualStyleBackColor = true;
            this.createAccountButton.Click += new System.EventHandler(this.createAccountButton_Click);
            // 
            // signInButton
            // 
            this.signInButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.signInButton.Location = new System.Drawing.Point(666, 529);
            this.signInButton.Name = "signInButton";
            this.signInButton.Size = new System.Drawing.Size(278, 78);
            this.signInButton.TabIndex = 8;
            this.signInButton.Text = "Sign In";
            this.signInButton.UseVisualStyleBackColor = true;
            this.signInButton.Click += new System.EventHandler(this.signInButton_Click);
            // 
            // invalidMessageLabel
            // 
            this.invalidMessageLabel.AutoSize = true;
            this.invalidMessageLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.invalidMessageLabel.ForeColor = System.Drawing.Color.Red;
            this.invalidMessageLabel.Location = new System.Drawing.Point(599, 449);
            this.invalidMessageLabel.Name = "invalidMessageLabel";
            this.invalidMessageLabel.Size = new System.Drawing.Size(404, 29);
            this.invalidMessageLabel.TabIndex = 9;
            this.invalidMessageLabel.Text = "Invalid email or password. Try again.";
            // 
            // welcomeLanguageSelector
            // 
            this.welcomeLanguageSelector.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.welcomeLanguageSelector.Font = new System.Drawing.Font("Sitka Banner", 14.1F, System.Drawing.FontStyle.Bold);
            this.welcomeLanguageSelector.Location = new System.Drawing.Point(1303, 11);
            this.welcomeLanguageSelector.Margin = new System.Windows.Forms.Padding(2);
            this.welcomeLanguageSelector.Name = "welcomeLanguageSelector";
            this.welcomeLanguageSelector.Size = new System.Drawing.Size(297, 58);
            this.welcomeLanguageSelector.TabIndex = 0;
            // 
            // LogInForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1611, 854);
            this.Controls.Add(this.invalidMessageLabel);
            this.Controls.Add(this.signInButton);
            this.Controls.Add(this.createAccountButton);
            this.Controls.Add(this.signUpLabel);
            this.Controls.Add(this.passwordLabel);
            this.Controls.Add(this.usernameLabel);
            this.Controls.Add(this.passwordTextBox);
            this.Controls.Add(this.welcomeLabel);
            this.Controls.Add(this.usernameTextBox);
            this.Controls.Add(this.welcomeLanguageSelector);
            this.Name = "LogInForm";
            this.Text = "Log In - CinemaHub";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Localization.LanguageSelector welcomeLanguageSelector;
        private System.Windows.Forms.TextBox usernameTextBox;
        private System.Windows.Forms.Label welcomeLabel;
        private System.Windows.Forms.TextBox passwordTextBox;
        private System.Windows.Forms.Label usernameLabel;
        private System.Windows.Forms.Label passwordLabel;
        private System.Windows.Forms.Label signUpLabel;
        private System.Windows.Forms.Button createAccountButton;
        private System.Windows.Forms.Button signInButton;
        private System.Windows.Forms.Label invalidMessageLabel;
    }
}