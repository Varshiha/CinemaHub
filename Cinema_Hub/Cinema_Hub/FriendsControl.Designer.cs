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
            this.languageSelector = new Cinema_Hub.Localization.LanguageSelector();
            this.searchUsersTextBox = new System.Windows.Forms.TextBox();
            this.cinemaHubDataSet = new Cinema_Hub.CinemaHubDataSet();
            this.usersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.usersTableAdapter = new Cinema_Hub.CinemaHubDataSetTableAdapters.UsersTableAdapter();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cinemaHubDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // headerPanel
            // 
            this.headerPanel.Controls.Add(this.languageSelector);
            this.headerPanel.Controls.Add(this.searchUsersTextBox);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Margin = new System.Windows.Forms.Padding(2);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Padding = new System.Windows.Forms.Padding(15, 12, 15, 12);
            this.headerPanel.Size = new System.Drawing.Size(1238, 76);
            this.headerPanel.TabIndex = 5;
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
            // searchUsersTextBox
            // 
            this.searchUsersTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.searchUsersTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.searchUsersTextBox.Font = new System.Drawing.Font("Britannic Bold", 9.900001F);
            this.searchUsersTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(39)))), ((int)(((byte)(32)))));
            this.searchUsersTextBox.Location = new System.Drawing.Point(17, 19);
            this.searchUsersTextBox.Margin = new System.Windows.Forms.Padding(2);
            this.searchUsersTextBox.Name = "searchUsersTextBox";
            this.searchUsersTextBox.Size = new System.Drawing.Size(1026, 37);
            this.searchUsersTextBox.TabIndex = 1;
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
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 25;
            this.listBox1.Location = new System.Drawing.Point(17, 93);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(1202, 554);
            this.listBox1.TabIndex = 6;
            // 
            // FriendsControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.headerPanel);
            this.ForeColor = System.Drawing.Color.DeepPink;
            this.Name = "FriendsControl";
            this.Size = new System.Drawing.Size(1238, 678);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cinemaHubDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel headerPanel;
        private Localization.LanguageSelector languageSelector;
        private System.Windows.Forms.TextBox searchUsersTextBox;
        private System.Windows.Forms.BindingSource usersBindingSource;
        private CinemaHubDataSet cinemaHubDataSet;
        private CinemaHubDataSetTableAdapters.UsersTableAdapter usersTableAdapter;
        private System.Windows.Forms.ListBox listBox1;
    }
}
