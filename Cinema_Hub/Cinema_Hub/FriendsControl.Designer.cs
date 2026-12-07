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
            this.headerPanel = new System.Windows.Forms.Panel();
            this.searchButton = new System.Windows.Forms.Button();
            this.usernameTextBox = new System.Windows.Forms.TextBox();
            this.cinemaHubDataSet = new Cinema_Hub.CinemaHubDataSet();
            this.usersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.usersTableAdapter = new Cinema_Hub.CinemaHubDataSetTableAdapters.UsersTableAdapter();
            this.searchResultLabel = new System.Windows.Forms.Label();
            this.addFriendButton = new System.Windows.Forms.Button();
            this.friendsListView = new System.Windows.Forms.ListView();
            this.friendCountLabel = new System.Windows.Forms.Label();
            this.removeFriendButton = new System.Windows.Forms.Button();
            this.friendsPanel = new System.Windows.Forms.Panel();
            this.languageSelector = new Cinema_Hub.Localization.LanguageSelector();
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
            this.headerPanel.Controls.Add(this.languageSelector);
            this.headerPanel.Controls.Add(this.usernameTextBox);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Margin = new System.Windows.Forms.Padding(2);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Padding = new System.Windows.Forms.Padding(15, 12, 15, 12);
            this.headerPanel.Size = new System.Drawing.Size(1238, 76);
            this.headerPanel.TabIndex = 5;
            // 
            // searchButton
            // 
            this.searchButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.searchButton.Font = new System.Drawing.Font("Sitka Banner", 10.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.searchButton.Location = new System.Drawing.Point(1049, 113);
            this.searchButton.Name = "searchButton";
            this.searchButton.Size = new System.Drawing.Size(169, 53);
            this.searchButton.TabIndex = 4;
            this.searchButton.Text = "Search";
            this.searchButton.UseVisualStyleBackColor = false;
            this.searchButton.Click += new System.EventHandler(this.searchButton_Click);
            // 
            // usernameTextBox
            // 
            this.usernameTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.usernameTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.usernameTextBox.Font = new System.Drawing.Font("Britannic Bold", 9.900001F);
            this.usernameTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(39)))), ((int)(((byte)(32)))));
            this.usernameTextBox.Location = new System.Drawing.Point(17, 19);
            this.usernameTextBox.Margin = new System.Windows.Forms.Padding(2);
            this.usernameTextBox.Name = "usernameTextBox";
            this.usernameTextBox.Size = new System.Drawing.Size(1007, 37);
            this.usernameTextBox.TabIndex = 1;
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
            this.searchResultLabel.Font = new System.Drawing.Font("Segoe UI", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchResultLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.searchResultLabel.Location = new System.Drawing.Point(22, 113);
            this.searchResultLabel.Name = "searchResultLabel";
            this.searchResultLabel.Size = new System.Drawing.Size(516, 53);
            this.searchResultLabel.TabIndex = 7;
            // 
            // addFriendButton
            // 
            this.addFriendButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.addFriendButton.Font = new System.Drawing.Font("Sitka Banner", 10.875F, System.Drawing.FontStyle.Bold);
            this.addFriendButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.addFriendButton.Location = new System.Drawing.Point(925, 245);
            this.addFriendButton.Name = "addFriendButton";
            this.addFriendButton.Size = new System.Drawing.Size(257, 53);
            this.addFriendButton.TabIndex = 8;
            this.addFriendButton.Text = "Add Friend";
            this.addFriendButton.UseVisualStyleBackColor = false;
            this.addFriendButton.Click += new System.EventHandler(this.addFriendButton_Click);
            // 
            // friendsListView
            // 
            this.friendsListView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.friendsListView.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.friendsListView.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.friendsListView.HideSelection = false;
            this.friendsListView.Location = new System.Drawing.Point(27, 327);
            this.friendsListView.Name = "friendsListView";
            this.friendsListView.Size = new System.Drawing.Size(789, 229);
            this.friendsListView.TabIndex = 9;
            this.friendsListView.UseCompatibleStateImageBehavior = false;
            // 
            // friendCountLabel
            // 
            this.friendCountLabel.Font = new System.Drawing.Font("Segoe UI", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.friendCountLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.friendCountLabel.Location = new System.Drawing.Point(22, 243);
            this.friendCountLabel.Name = "friendCountLabel";
            this.friendCountLabel.Size = new System.Drawing.Size(516, 53);
            this.friendCountLabel.TabIndex = 10;
            // 
            // removeFriendButton
            // 
            this.removeFriendButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.removeFriendButton.Font = new System.Drawing.Font("Sitka Banner", 10.875F, System.Drawing.FontStyle.Bold);
            this.removeFriendButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.removeFriendButton.Location = new System.Drawing.Point(925, 327);
            this.removeFriendButton.Name = "removeFriendButton";
            this.removeFriendButton.Size = new System.Drawing.Size(257, 53);
            this.removeFriendButton.TabIndex = 11;
            this.removeFriendButton.Text = "Remove Friend";
            this.removeFriendButton.UseVisualStyleBackColor = false;
            this.removeFriendButton.Click += new System.EventHandler(this.removeFriendButton_Click);
            // 
            // friendsPanel
            // 
            this.friendsPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.friendsPanel.Controls.Add(this.searchButton);
            this.friendsPanel.Controls.Add(this.removeFriendButton);
            this.friendsPanel.Controls.Add(this.friendCountLabel);
            this.friendsPanel.Controls.Add(this.addFriendButton);
            this.friendsPanel.Controls.Add(this.friendsListView);
            this.friendsPanel.Controls.Add(this.searchResultLabel);
            this.friendsPanel.Location = new System.Drawing.Point(0, 81);
            this.friendsPanel.Name = "friendsPanel";
            this.friendsPanel.Size = new System.Drawing.Size(1235, 594);
            this.friendsPanel.TabIndex = 12;
            // 
            // languageSelector
            // 
            this.languageSelector.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.languageSelector.Font = new System.Drawing.Font("Sitka Banner", 14.1F, System.Drawing.FontStyle.Bold);
            this.languageSelector.Location = new System.Drawing.Point(1049, 18);
            this.languageSelector.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.languageSelector.Name = "languageSelector";
            this.languageSelector.Size = new System.Drawing.Size(170, 47);
            this.languageSelector.TabIndex = 3;
            // 
            // object_724bd55e_66e6_4b62_92bd_76d61e29924d
            // 
            this.object_724bd55e_66e6_4b62_92bd_76d61e29924d.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.object_724bd55e_66e6_4b62_92bd_76d61e29924d.Font = new System.Drawing.Font("Sitka Banner", 10.875F, System.Drawing.FontStyle.Bold);
            this.object_724bd55e_66e6_4b62_92bd_76d61e29924d.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.object_724bd55e_66e6_4b62_92bd_76d61e29924d.Location = new System.Drawing.Point(935, 327);
            this.object_724bd55e_66e6_4b62_92bd_76d61e29924d.Name = "object_724bd55e_66e6_4b62_92bd_76d61e29924d";
            this.object_724bd55e_66e6_4b62_92bd_76d61e29924d.Size = new System.Drawing.Size(176, 53);
            this.object_724bd55e_66e6_4b62_92bd_76d61e29924d.TabIndex = 11;
            this.object_724bd55e_66e6_4b62_92bd_76d61e29924d.Text = "Remove Friend";
            this.object_724bd55e_66e6_4b62_92bd_76d61e29924d.UseVisualStyleBackColor = false;
            this.object_724bd55e_66e6_4b62_92bd_76d61e29924d.Visible = false;
            // 
            // object_1f77f2e8_055d_4fc5_bb12_7a584d226ea2
            // 
            this.object_1f77f2e8_055d_4fc5_bb12_7a584d226ea2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.object_1f77f2e8_055d_4fc5_bb12_7a584d226ea2.Font = new System.Drawing.Font("Sitka Banner", 10.875F, System.Drawing.FontStyle.Bold);
            this.object_1f77f2e8_055d_4fc5_bb12_7a584d226ea2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.object_1f77f2e8_055d_4fc5_bb12_7a584d226ea2.Location = new System.Drawing.Point(935, 327);
            this.object_1f77f2e8_055d_4fc5_bb12_7a584d226ea2.Name = "object_1f77f2e8_055d_4fc5_bb12_7a584d226ea2";
            this.object_1f77f2e8_055d_4fc5_bb12_7a584d226ea2.Size = new System.Drawing.Size(176, 53);
            this.object_1f77f2e8_055d_4fc5_bb12_7a584d226ea2.TabIndex = 11;
            this.object_1f77f2e8_055d_4fc5_bb12_7a584d226ea2.Text = "Remove Friend";
            this.object_1f77f2e8_055d_4fc5_bb12_7a584d226ea2.UseVisualStyleBackColor = false;
            this.object_1f77f2e8_055d_4fc5_bb12_7a584d226ea2.Visible = false;
            // 
            // FriendsControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.Controls.Add(this.headerPanel);
            this.Controls.Add(this.friendsPanel);
            this.ForeColor = System.Drawing.Color.DeepPink;
            this.Name = "FriendsControl";
            this.Size = new System.Drawing.Size(1238, 678);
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
