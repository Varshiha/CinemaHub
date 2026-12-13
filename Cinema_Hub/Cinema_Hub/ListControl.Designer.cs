namespace Cinema_Hub
{
    partial class ListControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ListControl));
            this.myListsLabel = new System.Windows.Forms.Label();
            this.listNameTextBox = new System.Windows.Forms.TextBox();
            this.createListButton = new System.Windows.Forms.Button();
            this.listsHeadingLabel = new System.Windows.Forms.Label();
            this.mediaHeadingLabel = new System.Windows.Forms.Label();
            this.personalListsListBox = new System.Windows.Forms.ListBox();
            this.listMediaListView = new System.Windows.Forms.ListView();
            this.titleColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.genreColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.yearColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.deleteListButton = new System.Windows.Forms.Button();
            this.mediaButtonsPanel = new System.Windows.Forms.TableLayoutPanel();
            this.shareListButton = new System.Windows.Forms.Button();
            this.removeMediaButton = new System.Windows.Forms.Button();
            this.addMediaButton = new System.Windows.Forms.Button();
            this.mediaButtonsPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // myListsLabel
            // 
            resources.ApplyResources(this.myListsLabel, "myListsLabel");
            this.myListsLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.myListsLabel.Name = "myListsLabel";
            // 
            // listNameTextBox
            // 
            resources.ApplyResources(this.listNameTextBox, "listNameTextBox");
            this.listNameTextBox.BackColor = System.Drawing.Color.White;
            this.listNameTextBox.ForeColor = System.Drawing.Color.Black;
            this.listNameTextBox.Name = "listNameTextBox";
            // 
            // createListButton
            // 
            resources.ApplyResources(this.createListButton, "createListButton");
            this.createListButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(114)))), ((int)(((byte)(133)))));
            this.createListButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.createListButton.FlatAppearance.BorderSize = 0;
            this.createListButton.ForeColor = System.Drawing.Color.White;
            this.createListButton.Name = "createListButton";
            this.createListButton.UseVisualStyleBackColor = false;
            this.createListButton.Click += new System.EventHandler(this.createListButton_Click);
            // 
            // listsHeadingLabel
            // 
            resources.ApplyResources(this.listsHeadingLabel, "listsHeadingLabel");
            this.listsHeadingLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(210)))), ((int)(((byte)(201)))));
            this.listsHeadingLabel.Name = "listsHeadingLabel";
            // 
            // mediaHeadingLabel
            // 
            resources.ApplyResources(this.mediaHeadingLabel, "mediaHeadingLabel");
            this.mediaHeadingLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(210)))), ((int)(((byte)(201)))));
            this.mediaHeadingLabel.Name = "mediaHeadingLabel";
            // 
            // personalListsListBox
            // 
            this.personalListsListBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(37)))), ((int)(((byte)(54)))));
            this.personalListsListBox.ForeColor = System.Drawing.Color.White;
            this.personalListsListBox.FormattingEnabled = true;
            resources.ApplyResources(this.personalListsListBox, "personalListsListBox");
            this.personalListsListBox.Name = "personalListsListBox";
            this.personalListsListBox.SelectedIndexChanged += new System.EventHandler(this.personalListsListBox_SelectedIndexChanged);
            // 
            // listMediaListView
            // 
            resources.ApplyResources(this.listMediaListView, "listMediaListView");
            this.listMediaListView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(37)))), ((int)(((byte)(54)))));
            this.listMediaListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.titleColumnHeader,
            this.genreColumnHeader,
            this.yearColumnHeader});
            this.listMediaListView.ForeColor = System.Drawing.Color.White;
            this.listMediaListView.HideSelection = false;
            this.listMediaListView.MultiSelect = false;
            this.listMediaListView.Name = "listMediaListView";
            this.listMediaListView.UseCompatibleStateImageBehavior = false;
            this.listMediaListView.View = System.Windows.Forms.View.Details;
            this.listMediaListView.SizeChanged += new System.EventHandler(this.listMediaListView_SizeChanged);
            // 
            // titleColumnHeader
            // 
            resources.ApplyResources(this.titleColumnHeader, "titleColumnHeader");
            // 
            // genreColumnHeader
            // 
            resources.ApplyResources(this.genreColumnHeader, "genreColumnHeader");
            // 
            // yearColumnHeader
            // 
            resources.ApplyResources(this.yearColumnHeader, "yearColumnHeader");
            // 
            // deleteListButton
            // 
            resources.ApplyResources(this.deleteListButton, "deleteListButton");
            this.deleteListButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(59)))), ((int)(((byte)(72)))));
            this.deleteListButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.deleteListButton.FlatAppearance.BorderSize = 0;
            this.deleteListButton.ForeColor = System.Drawing.Color.White;
            this.deleteListButton.Name = "deleteListButton";
            this.deleteListButton.UseVisualStyleBackColor = false;
            this.deleteListButton.Click += new System.EventHandler(this.deleteListButton_Click);
            // 
            // mediaButtonsPanel
            // 
            resources.ApplyResources(this.mediaButtonsPanel, "mediaButtonsPanel");
            this.mediaButtonsPanel.Controls.Add(this.shareListButton, 2, 0);
            this.mediaButtonsPanel.Controls.Add(this.removeMediaButton, 1, 0);
            this.mediaButtonsPanel.Controls.Add(this.addMediaButton, 0, 0);
            this.mediaButtonsPanel.Name = "mediaButtonsPanel";
            // 
            // shareListButton
            // 
            this.shareListButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(114)))), ((int)(((byte)(133)))));
            this.shareListButton.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.shareListButton, "shareListButton");
            this.shareListButton.FlatAppearance.BorderSize = 0;
            this.shareListButton.ForeColor = System.Drawing.Color.White;
            this.shareListButton.Name = "shareListButton";
            this.shareListButton.UseVisualStyleBackColor = false;
            this.shareListButton.Click += new System.EventHandler(this.shareListButton_Click);
            // 
            // removeMediaButton
            // 
            this.removeMediaButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(59)))), ((int)(((byte)(72)))));
            this.removeMediaButton.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.removeMediaButton, "removeMediaButton");
            this.removeMediaButton.FlatAppearance.BorderSize = 0;
            this.removeMediaButton.ForeColor = System.Drawing.Color.White;
            this.removeMediaButton.Name = "removeMediaButton";
            this.removeMediaButton.UseVisualStyleBackColor = false;
            this.removeMediaButton.Click += new System.EventHandler(this.removeMediaButton_Click);
            // 
            // addMediaButton
            // 
            this.addMediaButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(114)))), ((int)(((byte)(133)))));
            this.addMediaButton.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.addMediaButton, "addMediaButton");
            this.addMediaButton.FlatAppearance.BorderSize = 0;
            this.addMediaButton.ForeColor = System.Drawing.Color.White;
            this.addMediaButton.Name = "addMediaButton";
            this.addMediaButton.UseVisualStyleBackColor = false;
            this.addMediaButton.Click += new System.EventHandler(this.addMediaButton_Click);
            // 
            // ListControl
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.Controls.Add(this.mediaButtonsPanel);
            this.Controls.Add(this.deleteListButton);
            this.Controls.Add(this.listMediaListView);
            this.Controls.Add(this.personalListsListBox);
            this.Controls.Add(this.mediaHeadingLabel);
            this.Controls.Add(this.listsHeadingLabel);
            this.Controls.Add(this.createListButton);
            this.Controls.Add(this.listNameTextBox);
            this.Controls.Add(this.myListsLabel);
            this.Name = "ListControl";
            this.mediaButtonsPanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label myListsLabel;
        private System.Windows.Forms.TextBox listNameTextBox;
        private System.Windows.Forms.Button createListButton;
        private System.Windows.Forms.Label listsHeadingLabel;
        private System.Windows.Forms.Label mediaHeadingLabel;
        private System.Windows.Forms.ListBox personalListsListBox;
        private System.Windows.Forms.ListView listMediaListView;
        private System.Windows.Forms.ColumnHeader titleColumnHeader;
        private System.Windows.Forms.ColumnHeader genreColumnHeader;
        private System.Windows.Forms.ColumnHeader yearColumnHeader;
        private System.Windows.Forms.Button deleteListButton;
        private System.Windows.Forms.TableLayoutPanel mediaButtonsPanel;
        private System.Windows.Forms.Button shareListButton;
        private System.Windows.Forms.Button removeMediaButton;
        private System.Windows.Forms.Button addMediaButton;
    }
}
