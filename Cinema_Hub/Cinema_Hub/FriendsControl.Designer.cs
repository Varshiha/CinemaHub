namespace Cinema_Hub
{
    partial class FriendsControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FriendsControl));
            this.headerPanel = new System.Windows.Forms.Panel();
            this.languageSelector = new Cinema_Hub.Localization.LanguageSelector();
            this.usernameTextBox = new System.Windows.Forms.TextBox();
            this.searchButton = new System.Windows.Forms.Button();
            this.cinemaHubDataSet = new Cinema_Hub.CinemaHubDataSet();
            this.usersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.usersTableAdapter = new Cinema_Hub.CinemaHubDataSetTableAdapters.UsersTableAdapter();
            this.searchResultLabel = new System.Windows.Forms.Label();
            this.addFriendButton = new System.Windows.Forms.Button();
            this.friendsListView = new System.Windows.Forms.ListView();
            this.friendCountLabel = new System.Windows.Forms.Label();
            this.removeFriendButton = new System.Windows.Forms.Button();
            this.friendsPanel = new System.Windows.Forms.Panel();
            this.object_724bd55e_66e6_4b62_92bd_76d61e29924d = new System.Windows.Forms.Button();
            this.object_1f77f2e8_055d_4fc5_bb12_7a584d226ea2 = new System.Windows.Forms.Button();
            this.headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cinemaHubDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersBindingSource)).BeginInit();
            this.friendsPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // headerPanel
            // 
            resources.ApplyResources(this.headerPanel, "headerPanel");
            this.headerPanel.Controls.Add(this.languageSelector);
            this.headerPanel.Controls.Add(this.usernameTextBox);
            this.headerPanel.Name = "headerPanel";
            // 
            // languageSelector
            // 
            resources.ApplyResources(this.languageSelector, "languageSelector");
            this.languageSelector.Name = "languageSelector";
            // 
            // usernameTextBox
            // 
            resources.ApplyResources(this.usernameTextBox, "usernameTextBox");
            this.usernameTextBox.BackColor = System.Drawing.Color.White;
            this.usernameTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.usernameTextBox.ForeColor = System.Drawing.Color.Black;
            this.usernameTextBox.Name = "usernameTextBox";
            // 
            // searchButton
            // 
            resources.ApplyResources(this.searchButton, "searchButton");
            this.searchButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(114)))), ((int)(((byte)(133)))));
            this.searchButton.FlatAppearance.BorderSize = 0;
            this.searchButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.searchButton.Name = "searchButton";
            this.searchButton.UseVisualStyleBackColor = false;
            this.searchButton.Click += new System.EventHandler(this.searchButton_Click);
            // 
            // cinemaHubDataSet
            // 
            this.cinemaHubDataSet.DataSetName = "CinemaHubDataSet";
            this.cinemaHubDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // usersBindingSource
            // 
            this.usersBindingSource.DataMember = "Users";
            this.usersBindingSource.DataSource = this.cinemaHubDataSet;
            // 
            // usersTableAdapter
            // 
            this.usersTableAdapter.ClearBeforeFill = true;
            // 
            // searchResultLabel
            // 
            resources.ApplyResources(this.searchResultLabel, "searchResultLabel");
            this.searchResultLabel.BackColor = System.Drawing.Color.Transparent;
            this.searchResultLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.searchResultLabel.Name = "searchResultLabel";
            // 
            // addFriendButton
            // 
            resources.ApplyResources(this.addFriendButton, "addFriendButton");
            this.addFriendButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(166)))), ((int)(((byte)(183)))));
            this.addFriendButton.FlatAppearance.BorderSize = 0;
            this.addFriendButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.addFriendButton.Name = "addFriendButton";
            this.addFriendButton.UseVisualStyleBackColor = false;
            this.addFriendButton.Click += new System.EventHandler(this.addFriendButton_Click);
            // 
            // friendsListView
            // 
            resources.ApplyResources(this.friendsListView, "friendsListView");
            this.friendsListView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(37)))), ((int)(((byte)(54)))));
            this.friendsListView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.friendsListView.ForeColor = System.Drawing.Color.White;
            this.friendsListView.FullRowSelect = true;
            this.friendsListView.HideSelection = false;
            this.friendsListView.MultiSelect = false;
            this.friendsListView.Name = "friendsListView";
            this.friendsListView.UseCompatibleStateImageBehavior = false;
            // 
            // friendCountLabel
            // 
            resources.ApplyResources(this.friendCountLabel, "friendCountLabel");
            this.friendCountLabel.BackColor = System.Drawing.Color.Transparent;
            this.friendCountLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.friendCountLabel.Name = "friendCountLabel";
            // 
            // removeFriendButton
            // 
            resources.ApplyResources(this.removeFriendButton, "removeFriendButton");
            this.removeFriendButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(59)))), ((int)(((byte)(72)))));
            this.removeFriendButton.FlatAppearance.BorderSize = 0;
            this.removeFriendButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.removeFriendButton.Name = "removeFriendButton";
            this.removeFriendButton.UseVisualStyleBackColor = false;
            this.removeFriendButton.Click += new System.EventHandler(this.removeFriendButton_Click);
            // 
            // friendsPanel
            // 
            resources.ApplyResources(this.friendsPanel, "friendsPanel");
            this.friendsPanel.Controls.Add(this.searchButton);
            this.friendsPanel.Controls.Add(this.removeFriendButton);
            this.friendsPanel.Controls.Add(this.friendCountLabel);
            this.friendsPanel.Controls.Add(this.addFriendButton);
            this.friendsPanel.Controls.Add(this.friendsListView);
            this.friendsPanel.Controls.Add(this.searchResultLabel);
            this.friendsPanel.Name = "friendsPanel";
            // 
            // object_724bd55e_66e6_4b62_92bd_76d61e29924d
            // 
            resources.ApplyResources(this.object_724bd55e_66e6_4b62_92bd_76d61e29924d, "object_724bd55e_66e6_4b62_92bd_76d61e29924d");
            this.object_724bd55e_66e6_4b62_92bd_76d61e29924d.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.object_724bd55e_66e6_4b62_92bd_76d61e29924d.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.object_724bd55e_66e6_4b62_92bd_76d61e29924d.Name = "object_724bd55e_66e6_4b62_92bd_76d61e29924d";
            this.object_724bd55e_66e6_4b62_92bd_76d61e29924d.UseVisualStyleBackColor = false;
            // 
            // object_1f77f2e8_055d_4fc5_bb12_7a584d226ea2
            // 
            resources.ApplyResources(this.object_1f77f2e8_055d_4fc5_bb12_7a584d226ea2, "object_1f77f2e8_055d_4fc5_bb12_7a584d226ea2");
            this.object_1f77f2e8_055d_4fc5_bb12_7a584d226ea2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.object_1f77f2e8_055d_4fc5_bb12_7a584d226ea2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.object_1f77f2e8_055d_4fc5_bb12_7a584d226ea2.Name = "object_1f77f2e8_055d_4fc5_bb12_7a584d226ea2";
            this.object_1f77f2e8_055d_4fc5_bb12_7a584d226ea2.UseVisualStyleBackColor = false;
            // 
            // FriendsControl
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.Controls.Add(this.headerPanel);
            this.Controls.Add(this.friendsPanel);
            this.ForeColor = System.Drawing.Color.DeepPink;
            this.Name = "FriendsControl";
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cinemaHubDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersBindingSource)).EndInit();
            this.friendsPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel headerPanel;
        private Localization.LanguageSelector languageSelector;
        private System.Windows.Forms.TextBox usernameTextBox;
        private System.Windows.Forms.BindingSource usersBindingSource;
        private CinemaHubDataSet cinemaHubDataSet;
        private CinemaHubDataSetTableAdapters.UsersTableAdapter usersTableAdapter;
        private System.Windows.Forms.Button searchButton;
        private System.Windows.Forms.Label searchResultLabel;
        private System.Windows.Forms.Button addFriendButton;
        private System.Windows.Forms.ListView friendsListView;
        private System.Windows.Forms.Label friendCountLabel;
        private System.Windows.Forms.Button removeFriendButton;
        private System.Windows.Forms.Panel friendsPanel;
        private System.Windows.Forms.Button object_724bd55e_66e6_4b62_92bd_76d61e29924d;
        private System.Windows.Forms.Button object_1f77f2e8_055d_4fc5_bb12_7a584d226ea2;
    }
}
