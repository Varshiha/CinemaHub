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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainBrowseForm));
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
            this.languageSelector = new Cinema_Hub.Localization.LanguageSelector();
            this.genreComboBox = new System.Windows.Forms.ComboBox();
            this.mediaFlowLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.friendsControl = new Cinema_Hub.FriendsControl();
            this.viewReceivedRecommendationsControl = new Cinema_Hub.ReceivedRecommendationsControl();
            this.libraryListView = new System.Windows.Forms.ListView();
            this.titleColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.genreColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.yearColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.typeColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ratingColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.userProfileControl = new Cinema_Hub.ProfileControl();
            this.mainMenuStrip.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.mediaFlowLayoutPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainMenuStrip
            // 
            resources.ApplyResources(this.mainMenuStrip, "mainMenuStrip");
            this.mainMenuStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.mainMenuStrip.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.mainMenuStrip.ImageScalingSize = new System.Drawing.Size(40, 40);
            this.mainMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.browseToolStripMenuItem,
            this.myLibraryToolStripMenuItem,
            this.socialToolStripMenuItem,
            this.top10ToolStripMenuItem,
            this.accountToolStripMenuItem});
            this.mainMenuStrip.Name = "mainMenuStrip";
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
            resources.ApplyResources(this.browseToolStripMenuItem, "browseToolStripMenuItem");
            // 
            // allMediaToolStripMenuItem
            // 
            this.allMediaToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.allMediaToolStripMenuItem.Checked = true;
            this.allMediaToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.allMediaToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.allMediaToolStripMenuItem.Name = "allMediaToolStripMenuItem";
            resources.ApplyResources(this.allMediaToolStripMenuItem, "allMediaToolStripMenuItem");
            this.allMediaToolStripMenuItem.Click += new System.EventHandler(this.allMediaToolStripMenuItem_Click);
            // 
            // moviesToolStripMenuItem
            // 
            this.moviesToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.moviesToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.moviesToolStripMenuItem.Name = "moviesToolStripMenuItem";
            resources.ApplyResources(this.moviesToolStripMenuItem, "moviesToolStripMenuItem");
            this.moviesToolStripMenuItem.Click += new System.EventHandler(this.moviesToolStripMenuItem_Click);
            // 
            // tVShowsToolStripMenuItem
            // 
            this.tVShowsToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.tVShowsToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.tVShowsToolStripMenuItem.Name = "tVShowsToolStripMenuItem";
            resources.ApplyResources(this.tVShowsToolStripMenuItem, "tVShowsToolStripMenuItem");
            this.tVShowsToolStripMenuItem.Click += new System.EventHandler(this.tVShowsToolStripMenuItem_Click);
            // 
            // myLibraryToolStripMenuItem
            // 
            this.myLibraryToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.favoritesToolStripMenuItem,
            this.watchlistToolStripMenuItem});
            this.myLibraryToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.myLibraryToolStripMenuItem.Name = "myLibraryToolStripMenuItem";
            resources.ApplyResources(this.myLibraryToolStripMenuItem, "myLibraryToolStripMenuItem");
            // 
            // favoritesToolStripMenuItem
            // 
            this.favoritesToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.favoritesToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.favoritesToolStripMenuItem.Name = "favoritesToolStripMenuItem";
            resources.ApplyResources(this.favoritesToolStripMenuItem, "favoritesToolStripMenuItem");
            this.favoritesToolStripMenuItem.Click += new System.EventHandler(this.favoritesToolStripMenuItem_Click);
            // 
            // watchlistToolStripMenuItem
            // 
            this.watchlistToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.watchlistToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.watchlistToolStripMenuItem.Name = "watchlistToolStripMenuItem";
            resources.ApplyResources(this.watchlistToolStripMenuItem, "watchlistToolStripMenuItem");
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
            resources.ApplyResources(this.socialToolStripMenuItem, "socialToolStripMenuItem");
            // 
            // friendsToolStripMenuItem
            // 
            this.friendsToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.friendsToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.friendsToolStripMenuItem.Name = "friendsToolStripMenuItem";
            resources.ApplyResources(this.friendsToolStripMenuItem, "friendsToolStripMenuItem");
            this.friendsToolStripMenuItem.Click += new System.EventHandler(this.friendsToolStripMenuItem_Click);
            // 
            // recommendationListsToolStripMenuItem
            // 
            this.recommendationListsToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.recommendationListsToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.recommendationListsToolStripMenuItem.Name = "recommendationListsToolStripMenuItem";
            resources.ApplyResources(this.recommendationListsToolStripMenuItem, "recommendationListsToolStripMenuItem");
            this.recommendationListsToolStripMenuItem.Click += new System.EventHandler(this.recommendationListsToolStripMenuItem_Click);
            // 
            // receivedRecommendationsToolStripMenuItem
            // 
            this.receivedRecommendationsToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.receivedRecommendationsToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.receivedRecommendationsToolStripMenuItem.Name = "receivedRecommendationsToolStripMenuItem";
            resources.ApplyResources(this.receivedRecommendationsToolStripMenuItem, "receivedRecommendationsToolStripMenuItem");
            this.receivedRecommendationsToolStripMenuItem.Click += new System.EventHandler(this.receivedRecommendationsToolStripMenuItem_Click);
            // 
            // top10ToolStripMenuItem
            // 
            this.top10ToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.top10ToolStripMenuItem.Name = "top10ToolStripMenuItem";
            resources.ApplyResources(this.top10ToolStripMenuItem, "top10ToolStripMenuItem");
            this.top10ToolStripMenuItem.Click += new System.EventHandler(this.top10ToolStripMenuItem_Click);
            // 
            // accountToolStripMenuItem
            // 
            this.accountToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.myProfileToolStripMenuItem,
            this.logoutToolStripMenuItem});
            this.accountToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.accountToolStripMenuItem.Name = "accountToolStripMenuItem";
            resources.ApplyResources(this.accountToolStripMenuItem, "accountToolStripMenuItem");
            // 
            // myProfileToolStripMenuItem
            // 
            this.myProfileToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.myProfileToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.myProfileToolStripMenuItem.Name = "myProfileToolStripMenuItem";
            resources.ApplyResources(this.myProfileToolStripMenuItem, "myProfileToolStripMenuItem");
            this.myProfileToolStripMenuItem.Click += new System.EventHandler(this.myProfileToolStripMenuItem_Click);
            // 
            // logoutToolStripMenuItem
            // 
            this.logoutToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.logoutToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            resources.ApplyResources(this.logoutToolStripMenuItem, "logoutToolStripMenuItem");
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);
            // 
            // searchTextBox
            // 
            resources.ApplyResources(this.searchTextBox, "searchTextBox");
            this.searchTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.searchTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(39)))), ((int)(((byte)(32)))));
            this.searchTextBox.Name = "searchTextBox";
            this.searchTextBox.TextChanged += new System.EventHandler(this.searchTextBox_TextChanged);
            // 
            // headerPanel
            // 
            this.headerPanel.Controls.Add(this.languageSelector);
            this.headerPanel.Controls.Add(this.genreComboBox);
            this.headerPanel.Controls.Add(this.searchTextBox);
            resources.ApplyResources(this.headerPanel, "headerPanel");
            this.headerPanel.Name = "headerPanel";
            // 
            // languageSelector
            // 
            resources.ApplyResources(this.languageSelector, "languageSelector");
            this.languageSelector.Name = "languageSelector";
            // 
            // genreComboBox
            // 
            resources.ApplyResources(this.genreComboBox, "genreComboBox");
            this.genreComboBox.BackColor = System.Drawing.SystemColors.Window;
            this.genreComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.genreComboBox.FormattingEnabled = true;
            this.genreComboBox.Items.AddRange(new object[] {
            resources.GetString("genreComboBox.Items")});
            this.genreComboBox.Name = "genreComboBox";
            this.genreComboBox.SelectedIndexChanged += new System.EventHandler(this.genreComboBox_SelectedIndexChanged);
            // 
            // mediaFlowLayoutPanel
            // 
            resources.ApplyResources(this.mediaFlowLayoutPanel, "mediaFlowLayoutPanel");
            this.mediaFlowLayoutPanel.Controls.Add(this.friendsControl);
            this.mediaFlowLayoutPanel.Controls.Add(this.viewReceivedRecommendationsControl);
            this.mediaFlowLayoutPanel.Name = "mediaFlowLayoutPanel";
            // 
            // friendsControl
            // 
            this.friendsControl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.friendsControl.ForeColor = System.Drawing.Color.DeepPink;
            resources.ApplyResources(this.friendsControl, "friendsControl");
            this.friendsControl.Name = "friendsControl";
            // 
            // viewReceivedRecommendationsControl
            // 
            this.viewReceivedRecommendationsControl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            resources.ApplyResources(this.viewReceivedRecommendationsControl, "viewReceivedRecommendationsControl");
            this.viewReceivedRecommendationsControl.Name = "viewReceivedRecommendationsControl";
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
            resources.ApplyResources(this.libraryListView, "libraryListView");
            this.libraryListView.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.libraryListView.FullRowSelect = true;
            this.libraryListView.HideSelection = false;
            this.libraryListView.MultiSelect = false;
            this.libraryListView.Name = "libraryListView";
            this.libraryListView.UseCompatibleStateImageBehavior = false;
            this.libraryListView.View = System.Windows.Forms.View.Details;
            this.libraryListView.DoubleClick += new System.EventHandler(this.libraryListView_DoubleClick);
            // 
            // titleColumn
            // 
            resources.ApplyResources(this.titleColumn, "titleColumn");
            // 
            // genreColumn
            // 
            resources.ApplyResources(this.genreColumn, "genreColumn");
            // 
            // yearColumn
            // 
            resources.ApplyResources(this.yearColumn, "yearColumn");
            // 
            // typeColumn
            // 
            resources.ApplyResources(this.typeColumn, "typeColumn");
            // 
            // ratingColumn
            // 
            resources.ApplyResources(this.ratingColumn, "ratingColumn");
            // 
            // userProfileControl
            // 
            this.userProfileControl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.userProfileControl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            resources.ApplyResources(this.userProfileControl, "userProfileControl");
            this.userProfileControl.Name = "userProfileControl";
            // 
            // MainBrowseForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.Controls.Add(this.libraryListView);
            this.Controls.Add(this.mediaFlowLayoutPanel);
            this.Controls.Add(this.headerPanel);
            this.Controls.Add(this.mainMenuStrip);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.MainMenuStrip = this.mainMenuStrip;
            this.Name = "MainBrowseForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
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
        private ProfileControl userProfileControl;
        private FriendsControl friendsControl;
        private ReceivedRecommendationsControl viewReceivedRecommendationsControl;
    }
}