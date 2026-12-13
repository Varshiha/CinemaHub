namespace Cinema_Hub
{
    partial class MediaDetailsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MediaDetailsForm));
            this.posterPictureBox = new System.Windows.Forms.PictureBox();
            this.titleLabel = new System.Windows.Forms.Label();
            this.mediaInfoLabel = new System.Windows.Forms.Label();
            this.averageRatingLabel = new System.Windows.Forms.Label();
            this.synopsisTextLabel = new System.Windows.Forms.Label();
            this.favoriteButton = new System.Windows.Forms.Button();
            this.ratingLabel = new System.Windows.Forms.Label();
            this.ratingNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.yourReviewLabel = new System.Windows.Forms.Label();
            this.separatorLabel = new System.Windows.Forms.Panel();
            this.watchlistButton = new System.Windows.Forms.Button();
            this.saveRatingButton = new System.Windows.Forms.Button();
            this.reviewTextBox = new System.Windows.Forms.TextBox();
            this.saveReviewButton = new System.Windows.Forms.Button();
            this.deleteReviewButton = new System.Windows.Forms.Button();
            this.reviewsFlowLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.communityReviewsLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.posterPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ratingNumericUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // posterPictureBox
            // 
            resources.ApplyResources(this.posterPictureBox, "posterPictureBox");
            this.posterPictureBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.posterPictureBox.Name = "posterPictureBox";
            this.posterPictureBox.TabStop = false;
            // 
            // titleLabel
            // 
            resources.ApplyResources(this.titleLabel, "titleLabel");
            this.titleLabel.BackColor = System.Drawing.Color.Transparent;
            this.titleLabel.Name = "titleLabel";
            // 
            // mediaInfoLabel
            // 
            resources.ApplyResources(this.mediaInfoLabel, "mediaInfoLabel");
            this.mediaInfoLabel.BackColor = System.Drawing.Color.Transparent;
            this.mediaInfoLabel.Name = "mediaInfoLabel";
            // 
            // averageRatingLabel
            // 
            resources.ApplyResources(this.averageRatingLabel, "averageRatingLabel");
            this.averageRatingLabel.BackColor = System.Drawing.Color.Transparent;
            this.averageRatingLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(210)))), ((int)(((byte)(201)))));
            this.averageRatingLabel.Name = "averageRatingLabel";
            // 
            // synopsisTextLabel
            // 
            resources.ApplyResources(this.synopsisTextLabel, "synopsisTextLabel");
            this.synopsisTextLabel.BackColor = System.Drawing.Color.Transparent;
            this.synopsisTextLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.synopsisTextLabel.Name = "synopsisTextLabel";
            // 
            // favoriteButton
            // 
            resources.ApplyResources(this.favoriteButton, "favoriteButton");
            this.favoriteButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.favoriteButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.favoriteButton.FlatAppearance.BorderSize = 0;
            this.favoriteButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.favoriteButton.Name = "favoriteButton";
            this.favoriteButton.UseVisualStyleBackColor = false;
            this.favoriteButton.Click += new System.EventHandler(this.favoriteButton_Click);
            // 
            // ratingLabel
            // 
            resources.ApplyResources(this.ratingLabel, "ratingLabel");
            this.ratingLabel.BackColor = System.Drawing.Color.Transparent;
            this.ratingLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.ratingLabel.Name = "ratingLabel";
            // 
            // ratingNumericUpDown
            // 
            resources.ApplyResources(this.ratingNumericUpDown, "ratingNumericUpDown");
            this.ratingNumericUpDown.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.ratingNumericUpDown.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.ratingNumericUpDown.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.ratingNumericUpDown.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.ratingNumericUpDown.Name = "ratingNumericUpDown";
            this.ratingNumericUpDown.ReadOnly = true;
            this.ratingNumericUpDown.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // yourReviewLabel
            // 
            resources.ApplyResources(this.yourReviewLabel, "yourReviewLabel");
            this.yourReviewLabel.BackColor = System.Drawing.Color.Transparent;
            this.yourReviewLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(210)))), ((int)(((byte)(201)))));
            this.yourReviewLabel.Name = "yourReviewLabel";
            // 
            // separatorLabel
            // 
            resources.ApplyResources(this.separatorLabel, "separatorLabel");
            this.separatorLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.separatorLabel.Name = "separatorLabel";
            // 
            // watchlistButton
            // 
            resources.ApplyResources(this.watchlistButton, "watchlistButton");
            this.watchlistButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.watchlistButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.watchlistButton.FlatAppearance.BorderSize = 0;
            this.watchlistButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.watchlistButton.Name = "watchlistButton";
            this.watchlistButton.UseVisualStyleBackColor = false;
            this.watchlistButton.Click += new System.EventHandler(this.watchlistButton_Click);
            // 
            // saveRatingButton
            // 
            resources.ApplyResources(this.saveRatingButton, "saveRatingButton");
            this.saveRatingButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.saveRatingButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.saveRatingButton.FlatAppearance.BorderSize = 0;
            this.saveRatingButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.saveRatingButton.Name = "saveRatingButton";
            this.saveRatingButton.UseVisualStyleBackColor = false;
            this.saveRatingButton.Click += new System.EventHandler(this.saveRatingButton_Click);
            // 
            // reviewTextBox
            // 
            resources.ApplyResources(this.reviewTextBox, "reviewTextBox");
            this.reviewTextBox.Name = "reviewTextBox";
            // 
            // saveReviewButton
            // 
            resources.ApplyResources(this.saveReviewButton, "saveReviewButton");
            this.saveReviewButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.saveReviewButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.saveReviewButton.FlatAppearance.BorderSize = 0;
            this.saveReviewButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.saveReviewButton.Name = "saveReviewButton";
            this.saveReviewButton.UseVisualStyleBackColor = false;
            this.saveReviewButton.Click += new System.EventHandler(this.saveReviewButton_Click);
            // 
            // deleteReviewButton
            // 
            resources.ApplyResources(this.deleteReviewButton, "deleteReviewButton");
            this.deleteReviewButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.deleteReviewButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.deleteReviewButton.FlatAppearance.BorderSize = 0;
            this.deleteReviewButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.deleteReviewButton.Name = "deleteReviewButton";
            this.deleteReviewButton.UseVisualStyleBackColor = false;
            this.deleteReviewButton.Click += new System.EventHandler(this.deleteReviewButton_Click);
            // 
            // reviewsFlowLayoutPanel
            // 
            resources.ApplyResources(this.reviewsFlowLayoutPanel, "reviewsFlowLayoutPanel");
            this.reviewsFlowLayoutPanel.Name = "reviewsFlowLayoutPanel";
            // 
            // communityReviewsLabel
            // 
            resources.ApplyResources(this.communityReviewsLabel, "communityReviewsLabel");
            this.communityReviewsLabel.BackColor = System.Drawing.Color.Transparent;
            this.communityReviewsLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(210)))), ((int)(((byte)(201)))));
            this.communityReviewsLabel.Name = "communityReviewsLabel";
            // 
            // MediaDetailsForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.Controls.Add(this.communityReviewsLabel);
            this.Controls.Add(this.reviewsFlowLayoutPanel);
            this.Controls.Add(this.deleteReviewButton);
            this.Controls.Add(this.saveReviewButton);
            this.Controls.Add(this.saveRatingButton);
            this.Controls.Add(this.yourReviewLabel);
            this.Controls.Add(this.reviewTextBox);
            this.Controls.Add(this.watchlistButton);
            this.Controls.Add(this.separatorLabel);
            this.Controls.Add(this.ratingNumericUpDown);
            this.Controls.Add(this.ratingLabel);
            this.Controls.Add(this.favoriteButton);
            this.Controls.Add(this.synopsisTextLabel);
            this.Controls.Add(this.averageRatingLabel);
            this.Controls.Add(this.mediaInfoLabel);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.posterPictureBox);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MediaDetailsForm";
            this.Shown += new System.EventHandler(this.MediaDetailsForm_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.posterPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ratingNumericUpDown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox posterPictureBox;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label mediaInfoLabel;
        private System.Windows.Forms.Label averageRatingLabel;
        private System.Windows.Forms.Label synopsisTextLabel;
        private System.Windows.Forms.Button favoriteButton;
        private System.Windows.Forms.Label ratingLabel;
        private System.Windows.Forms.NumericUpDown ratingNumericUpDown;
        private System.Windows.Forms.Label yourReviewLabel;
        private System.Windows.Forms.Panel separatorLabel;
        private System.Windows.Forms.Button watchlistButton;
        private System.Windows.Forms.Button saveRatingButton;
        private System.Windows.Forms.Button deleteReviewButton;
        private System.Windows.Forms.Button saveReviewButton;
        private System.Windows.Forms.TextBox reviewTextBox;
        private System.Windows.Forms.FlowLayoutPanel reviewsFlowLayoutPanel;
        private System.Windows.Forms.Label communityReviewsLabel;
    }
}