namespace Cinema_Hub
{
    partial class MainBrowseForm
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
            this.mainMenuStrip = new System.Windows.Forms.MenuStrip();
            this.browseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.allMediaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.moviesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tVShowsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.myLibraryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.favoritesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.watchlistToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.socialToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.friendsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.recommendationListsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.receivedRecommendationsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.top10ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.accountToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.myProfileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.searchTextBox = new System.Windows.Forms.TextBox();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.genreComboBox = new System.Windows.Forms.ComboBox();
            this.mediaFlowLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.libraryListView = new System.Windows.Forms.ListView();
            this.titleColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.genreColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.yearColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.typeColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ratingColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.languageSelector = new Cinema_Hub.Localization.LanguageSelector();
            this.profileControl1 = new Cinema_Hub.ProfileControl();
            this.mainMenuStrip.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.mediaFlowLayoutPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainMenuStrip
            // 
            this.mainMenuStrip.AutoSize = false;
            this.mainMenuStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.mainMenuStrip.Font = new System.Drawing.Font("Sitka Banner", 14.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mainMenuStrip.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.mainMenuStrip.ImageScalingSize = new System.Drawing.Size(40, 40);
            this.mainMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.browseToolStripMenuItem,
            this.myLibraryToolStripMenuItem,
            this.socialToolStripMenuItem,
            this.top10ToolStripMenuItem,
            this.accountToolStripMenuItem});
            this.mainMenuStrip.Location = new System.Drawing.Point(0, 0);
            this.mainMenuStrip.Name = "mainMenuStrip";
            this.mainMenuStrip.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.mainMenuStrip.Size = new System.Drawing.Size(1194, 80);
            this.mainMenuStrip.TabIndex = 0;
            this.mainMenuStrip.Text = "maniMenuStrip";
            // 
            // browseToolStripMenuItem
            // 
            this.browseToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.browseToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.allMediaToolStripMenuItem,
            this.moviesToolStripMenuItem,
            this.tVShowsToolStripMenuItem});
            this.browseToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.browseToolStripMenuItem.Name = "browseToolStripMenuItem";
            this.browseToolStripMenuItem.Size = new System.Drawing.Size(157, 76);
            this.browseToolStripMenuItem.Text = "Browse";
            // 
            // allMediaToolStripMenuItem
            // 
            this.allMediaToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.allMediaToolStripMenuItem.Checked = true;
            this.allMediaToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.allMediaToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.allMediaToolStripMenuItem.Name = "allMediaToolStripMenuItem";
            this.allMediaToolStripMenuItem.Size = new System.Drawing.Size(320, 64);
            this.allMediaToolStripMenuItem.Text = "All Media";
            this.allMediaToolStripMenuItem.Click += new System.EventHandler(this.allMediaToolStripMenuItem_Click);
            // 
            // moviesToolStripMenuItem
            // 
            this.moviesToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.moviesToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.moviesToolStripMenuItem.Name = "moviesToolStripMenuItem";
            this.moviesToolStripMenuItem.Size = new System.Drawing.Size(320, 64);
            this.moviesToolStripMenuItem.Text = "Movies";
            this.moviesToolStripMenuItem.Click += new System.EventHandler(this.moviesToolStripMenuItem_Click);
            // 
            // tVShowsToolStripMenuItem
            // 
            this.tVShowsToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.tVShowsToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.tVShowsToolStripMenuItem.Name = "tVShowsToolStripMenuItem";
            this.tVShowsToolStripMenuItem.Size = new System.Drawing.Size(320, 64);
            this.tVShowsToolStripMenuItem.Text = "TV Shows";
            this.tVShowsToolStripMenuItem.Click += new System.EventHandler(this.tVShowsToolStripMenuItem_Click);
            // 
            // myLibraryToolStripMenuItem
            // 
            this.myLibraryToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.favoritesToolStripMenuItem,
            this.watchlistToolStripMenuItem});
            this.myLibraryToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.myLibraryToolStripMenuItem.Name = "myLibraryToolStripMenuItem";
            this.myLibraryToolStripMenuItem.Size = new System.Drawing.Size(216, 76);
            this.myLibraryToolStripMenuItem.Text = "My Library";
            // 
            // favoritesToolStripMenuItem
            // 
            this.favoritesToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.favoritesToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.favoritesToolStripMenuItem.Name = "favoritesToolStripMenuItem";
            this.favoritesToolStripMenuItem.Size = new System.Drawing.Size(310, 64);
            this.favoritesToolStripMenuItem.Text = "Favorites";
            this.favoritesToolStripMenuItem.Click += new System.EventHandler(this.favoritesToolStripMenuItem_Click);
            // 
            // watchlistToolStripMenuItem
            // 
            this.watchlistToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.watchlistToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.watchlistToolStripMenuItem.Name = "watchlistToolStripMenuItem";
            this.watchlistToolStripMenuItem.Size = new System.Drawing.Size(310, 64);
            this.watchlistToolStripMenuItem.Text = "Watchlist";
            this.watchlistToolStripMenuItem.Click += new System.EventHandler(this.watchlistToolStripMenuItem_Click);
            // 
            // socialToolStripMenuItem
            // 
            this.socialToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.friendsToolStripMenuItem,
            this.recommendationListsToolStripMenuItem,
            this.receivedRecommendationsToolStripMenuItem});
            this.socialToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.socialToolStripMenuItem.Name = "socialToolStripMenuItem";
            this.socialToolStripMenuItem.Size = new System.Drawing.Size(135, 76);
            this.socialToolStripMenuItem.Text = "Social";
            // 
            // friendsToolStripMenuItem
            // 
            this.friendsToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.friendsToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.friendsToolStripMenuItem.Name = "friendsToolStripMenuItem";
            this.friendsToolStripMenuItem.Size = new System.Drawing.Size(600, 64);
            this.friendsToolStripMenuItem.Text = "Friends";
            // 
            // recommendationListsToolStripMenuItem
            // 
            this.recommendationListsToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.recommendationListsToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.recommendationListsToolStripMenuItem.Name = "recommendationListsToolStripMenuItem";
            this.recommendationListsToolStripMenuItem.Size = new System.Drawing.Size(600, 64);
            this.recommendationListsToolStripMenuItem.Text = "Recommendation Lists";
            // 
            // receivedRecommendationsToolStripMenuItem
            // 
            this.receivedRecommendationsToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.receivedRecommendationsToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.receivedRecommendationsToolStripMenuItem.Name = "receivedRecommendationsToolStripMenuItem";
            this.receivedRecommendationsToolStripMenuItem.Size = new System.Drawing.Size(600, 64);
            this.receivedRecommendationsToolStripMenuItem.Text = "Received Recommendations";
            // 
            // top10ToolStripMenuItem
            // 
            this.top10ToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.top10ToolStripMenuItem.Name = "top10ToolStripMenuItem";
            this.top10ToolStripMenuItem.Size = new System.Drawing.Size(144, 76);
            this.top10ToolStripMenuItem.Text = "Top 10";
            this.top10ToolStripMenuItem.Click += new System.EventHandler(this.top10ToolStripMenuItem_Click);
            // 
            // accountToolStripMenuItem
            // 
            this.accountToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.myProfileToolStripMenuItem,
            this.logoutToolStripMenuItem});
            this.accountToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.accountToolStripMenuItem.Name = "accountToolStripMenuItem";
            this.accountToolStripMenuItem.Size = new System.Drawing.Size(167, 76);
            this.accountToolStripMenuItem.Text = "Account";
            // 
            // myProfileToolStripMenuItem
            // 
            this.myProfileToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.myProfileToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.myProfileToolStripMenuItem.Name = "myProfileToolStripMenuItem";
            this.myProfileToolStripMenuItem.Size = new System.Drawing.Size(325, 64);
            this.myProfileToolStripMenuItem.Text = "My Profile";
            this.myProfileToolStripMenuItem.Click += new System.EventHandler(this.myProfileToolStripMenuItem_Click);
            // 
            // logoutToolStripMenuItem
            // 
            this.logoutToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.logoutToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            this.logoutToolStripMenuItem.Size = new System.Drawing.Size(325, 64);
            this.logoutToolStripMenuItem.Text = "Logout";
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);
            // 
            // searchTextBox
            // 
            this.searchTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.searchTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.searchTextBox.Font = new System.Drawing.Font("Britannic Bold", 9.900001F);
            this.searchTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(39)))), ((int)(((byte)(32)))));
            this.searchTextBox.Location = new System.Drawing.Point(17, 19);
            this.searchTextBox.Margin = new System.Windows.Forms.Padding(2);
            this.searchTextBox.Name = "searchTextBox";
            this.searchTextBox.Size = new System.Drawing.Size(741, 37);
            this.searchTextBox.TabIndex = 1;
            this.searchTextBox.TextChanged += new System.EventHandler(this.searchTextBox_TextChanged);
            // 
            // headerPanel
            // 
            this.headerPanel.Controls.Add(this.languageSelector);
            this.headerPanel.Controls.Add(this.genreComboBox);
            this.headerPanel.Controls.Add(this.searchTextBox);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 80);
            this.headerPanel.Margin = new System.Windows.Forms.Padding(2);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Padding = new System.Windows.Forms.Padding(15, 12, 15, 12);
            this.headerPanel.Size = new System.Drawing.Size(1194, 76);
            this.headerPanel.TabIndex = 4;
            // 
            // genreComboBox
            // 
            this.genreComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.genreComboBox.BackColor = System.Drawing.SystemColors.Window;
            this.genreComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.genreComboBox.Font = new System.Drawing.Font("Britannic Bold", 9.900001F);
            this.genreComboBox.FormattingEnabled = true;
            this.genreComboBox.Items.AddRange(new object[] {
            ""});
            this.genreComboBox.Location = new System.Drawing.Point(770, 18);
            this.genreComboBox.Margin = new System.Windows.Forms.Padding(2);
            this.genreComboBox.Name = "genreComboBox";
            this.genreComboBox.Size = new System.Drawing.Size(222, 37);
            this.genreComboBox.TabIndex = 2;
            this.genreComboBox.SelectedIndexChanged += new System.EventHandler(this.genreComboBox_SelectedIndexChanged);
            // 
            // mediaFlowLayoutPanel
            // 
            this.mediaFlowLayoutPanel.AutoScroll = true;
            this.mediaFlowLayoutPanel.Controls.Add(this.profileControl1);
            this.mediaFlowLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mediaFlowLayoutPanel.Location = new System.Drawing.Point(0, 156);
            this.mediaFlowLayoutPanel.Margin = new System.Windows.Forms.Padding(2);
            this.mediaFlowLayoutPanel.Name = "mediaFlowLayoutPanel";
            this.mediaFlowLayoutPanel.Padding = new System.Windows.Forms.Padding(8);
            this.mediaFlowLayoutPanel.Size = new System.Drawing.Size(1194, 723);
            this.mediaFlowLayoutPanel.TabIndex = 5;
            // 
            // libraryListView
            // 
            this.libraryListView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.libraryListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.titleColumn,
            this.genreColumn,
            this.yearColumn,
            this.typeColumn,
            this.ratingColumn});
            this.libraryListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.libraryListView.Font = new System.Drawing.Font("Segoe UI", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.libraryListView.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.libraryListView.FullRowSelect = true;
            this.libraryListView.HideSelection = false;
            this.libraryListView.Location = new System.Drawing.Point(0, 156);
            this.libraryListView.Margin = new System.Windows.Forms.Padding(2);
            this.libraryListView.MultiSelect = false;
            this.libraryListView.Name = "libraryListView";
            this.libraryListView.Size = new System.Drawing.Size(1194, 723);
            this.libraryListView.TabIndex = 0;
            this.libraryListView.UseCompatibleStateImageBehavior = false;
            this.libraryListView.View = System.Windows.Forms.View.Details;
            this.libraryListView.Visible = false;
            this.libraryListView.SelectedIndexChanged += new System.EventHandler(this.libraryListView_SelectedIndexChanged);
            this.libraryListView.DoubleClick += new System.EventHandler(this.libraryListView_DoubleClick);
            // 
            // titleColumn
            // 
            this.titleColumn.Text = "Title";
            this.titleColumn.Width = 350;
            // 
            // genreColumn
            // 
            this.genreColumn.Text = "Genre";
            this.genreColumn.Width = 180;
            // 
            // yearColumn
            // 
            this.yearColumn.Text = "Year";
            this.yearColumn.Width = 100;
            // 
            // typeColumn
            // 
            this.typeColumn.Text = "Type";
            this.typeColumn.Width = 150;
            // 
            // ratingColumn
            // 
            this.ratingColumn.Text = "Average Rating";
            this.ratingColumn.Width = 180;
            // 
            // languageSelector
            // 
            this.languageSelector.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.languageSelector.Font = new System.Drawing.Font("Sitka Banner", 14.1F, System.Drawing.FontStyle.Bold);
            this.languageSelector.Location = new System.Drawing.Point(1005, 18);
            this.languageSelector.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.languageSelector.Name = "languageSelector";
            this.languageSelector.Size = new System.Drawing.Size(170, 47);
            this.languageSelector.TabIndex = 3;
            // 
            // profileControl1
            // 
            this.profileControl1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.profileControl1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.profileControl1.Location = new System.Drawing.Point(11, 11);
            this.profileControl1.Name = "profileControl1";
            this.profileControl1.Size = new System.Drawing.Size(1183, 718);
            this.profileControl1.TabIndex = 0;
            // 
            // MainBrowseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.ClientSize = new System.Drawing.Size(1194, 879);
            this.Controls.Add(this.libraryListView);
            this.Controls.Add(this.mediaFlowLayoutPanel);
            this.Controls.Add(this.headerPanel);
            this.Controls.Add(this.mainMenuStrip);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.MainMenuStrip = this.mainMenuStrip;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MinimumSize = new System.Drawing.Size(1206, 820);
            this.Name = "MainBrowseForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CinemaHub";
            this.mainMenuStrip.ResumeLayout(false);
            this.mainMenuStrip.PerformLayout();
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.mediaFlowLayoutPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.MenuStrip mainMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem browseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem allMediaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem moviesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tVShowsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem myLibraryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem favoritesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem watchlistToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem socialToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem friendsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem recommendationListsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem receivedRecommendationsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem top10ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem accountToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem myProfileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;
        private System.Windows.Forms.TextBox searchTextBox;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.ComboBox genreComboBox;
        private System.Windows.Forms.FlowLayoutPanel mediaFlowLayoutPanel;
        private System.Windows.Forms.ListView libraryListView;
        private System.Windows.Forms.ColumnHeader titleColumn;
        private System.Windows.Forms.ColumnHeader genreColumn;
        private System.Windows.Forms.ColumnHeader yearColumn;
        private System.Windows.Forms.ColumnHeader typeColumn;
        private System.Windows.Forms.ColumnHeader ratingColumn;
        private Localization.LanguageSelector languageSelector;
        private ProfileControl profileControl1;
    }
}