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
            this.posterPictureBox = new System.Windows.Forms.PictureBox();
            this.titleLabel = new System.Windows.Forms.Label();
            this.mediaInfoLabel = new System.Windows.Forms.Label();
            this.averageRatingLabel = new System.Windows.Forms.Label();
            this.synopsisTextLabel = new System.Windows.Forms.Label();
            this.favoriteButton = new System.Windows.Forms.Button();
            this.ratingLabel = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.reviewsLabel = new System.Windows.Forms.Label();
            this.separatorLabel = new System.Windows.Forms.Panel();
            this.watchlistButton = new System.Windows.Forms.Button();
            this.saveRatingButton = new System.Windows.Forms.Button();
            this.reviewsPanel = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.posterPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.SuspendLayout();
            // 
            // posterPictureBox
            // 
            this.posterPictureBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(114)))), ((int)(((byte)(133)))));
            this.posterPictureBox.Location = new System.Drawing.Point(30, 30);
            this.posterPictureBox.Name = "posterPictureBox";
            this.posterPictureBox.Size = new System.Drawing.Size(330, 540);
            this.posterPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.posterPictureBox.TabIndex = 0;
            this.posterPictureBox.TabStop = false;
            // 
            // titleLabel
            // 
            this.titleLabel.BackColor = System.Drawing.Color.Transparent;
            this.titleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.Location = new System.Drawing.Point(390, 30);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(760, 77);
            this.titleLabel.TabIndex = 1;
            this.titleLabel.Text = "Movie Title";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // mediaInfoLabel
            // 
            this.mediaInfoLabel.BackColor = System.Drawing.Color.Transparent;
            this.mediaInfoLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mediaInfoLabel.Location = new System.Drawing.Point(399, 107);
            this.mediaInfoLabel.Name = "mediaInfoLabel";
            this.mediaInfoLabel.Size = new System.Drawing.Size(737, 56);
            this.mediaInfoLabel.TabIndex = 2;
            this.mediaInfoLabel.Text = "Genre | Year | Type";
            this.mediaInfoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // averageRatingLabel
            // 
            this.averageRatingLabel.BackColor = System.Drawing.Color.Transparent;
            this.averageRatingLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.averageRatingLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(210)))), ((int)(((byte)(201)))));
            this.averageRatingLabel.Location = new System.Drawing.Point(399, 174);
            this.averageRatingLabel.Name = "averageRatingLabel";
            this.averageRatingLabel.Size = new System.Drawing.Size(481, 60);
            this.averageRatingLabel.TabIndex = 3;
            this.averageRatingLabel.Text = "★ Not rated yet";
            this.averageRatingLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // synopsisTextLabel
            // 
            this.synopsisTextLabel.BackColor = System.Drawing.Color.Transparent;
            this.synopsisTextLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.synopsisTextLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.synopsisTextLabel.Location = new System.Drawing.Point(400, 256);
            this.synopsisTextLabel.Name = "synopsisTextLabel";
            this.synopsisTextLabel.Size = new System.Drawing.Size(720, 98);
            this.synopsisTextLabel.TabIndex = 5;
            this.synopsisTextLabel.Text = "Synopsis";
            // 
            // favoriteButton
            // 
            this.favoriteButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.favoriteButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.favoriteButton.FlatAppearance.BorderSize = 0;
            this.favoriteButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.favoriteButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.favoriteButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.favoriteButton.Location = new System.Drawing.Point(402, 357);
            this.favoriteButton.Name = "favoriteButton";
            this.favoriteButton.Size = new System.Drawing.Size(748, 60);
            this.favoriteButton.TabIndex = 6;
            this.favoriteButton.Text = "♡ Add to Favorites";
            this.favoriteButton.UseVisualStyleBackColor = false;
            this.favoriteButton.Click += new System.EventHandler(this.favoriteButton_Click);
            // 
            // ratingLabel
            // 
            this.ratingLabel.BackColor = System.Drawing.Color.Transparent;
            this.ratingLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ratingLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.ratingLabel.Location = new System.Drawing.Point(531, 523);
            this.ratingLabel.Name = "ratingLabel";
            this.ratingLabel.Size = new System.Drawing.Size(180, 38);
            this.ratingLabel.TabIndex = 9;
            this.ratingLabel.Text = "Your rating: ";
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.numericUpDown1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.numericUpDown1.Location = new System.Drawing.Point(731, 520);
            this.numericUpDown1.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.ReadOnly = true;
            this.numericUpDown1.Size = new System.Drawing.Size(79, 38);
            this.numericUpDown1.TabIndex = 10;
            this.numericUpDown1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // reviewsLabel
            // 
            this.reviewsLabel.BackColor = System.Drawing.Color.Transparent;
            this.reviewsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reviewsLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(210)))), ((int)(((byte)(201)))));
            this.reviewsLabel.Location = new System.Drawing.Point(23, 591);
            this.reviewsLabel.Name = "reviewsLabel";
            this.reviewsLabel.Size = new System.Drawing.Size(197, 66);
            this.reviewsLabel.TabIndex = 11;
            this.reviewsLabel.Text = "Reviews";
            this.reviewsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // separatorLabel
            // 
            this.separatorLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.separatorLabel.Location = new System.Drawing.Point(402, 237);
            this.separatorLabel.Name = "separatorLabel";
            this.separatorLabel.Size = new System.Drawing.Size(748, 3);
            this.separatorLabel.TabIndex = 12;
            // 
            // watchlistButton
            // 
            this.watchlistButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.watchlistButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.watchlistButton.FlatAppearance.BorderSize = 0;
            this.watchlistButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.watchlistButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.watchlistButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.watchlistButton.Location = new System.Drawing.Point(402, 423);
            this.watchlistButton.Name = "watchlistButton";
            this.watchlistButton.Size = new System.Drawing.Size(748, 60);
            this.watchlistButton.TabIndex = 13;
            this.watchlistButton.Text = "+ Add to watchlist";
            this.watchlistButton.UseVisualStyleBackColor = false;
            this.watchlistButton.Click += new System.EventHandler(this.watchlistButton_Click);
            // 
            // saveRatingButton
            // 
            this.saveRatingButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.saveRatingButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.saveRatingButton.FlatAppearance.BorderSize = 0;
            this.saveRatingButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveRatingButton.Font = new System.Drawing.Font("Segoe UI", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.saveRatingButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.saveRatingButton.Location = new System.Drawing.Point(841, 515);
            this.saveRatingButton.Name = "saveRatingButton";
            this.saveRatingButton.Size = new System.Drawing.Size(309, 45);
            this.saveRatingButton.TabIndex = 14;
            this.saveRatingButton.Text = "Save Rating";
            this.saveRatingButton.UseVisualStyleBackColor = false;
            // 
            // reviewsPanel
            // 
            this.reviewsPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.reviewsPanel.ForeColor = System.Drawing.Color.White;
            this.reviewsPanel.Location = new System.Drawing.Point(30, 661);
            this.reviewsPanel.Name = "reviewsPanel";
            this.reviewsPanel.Size = new System.Drawing.Size(1120, 100);
            this.reviewsPanel.TabIndex = 15;
            // 
            // MediaDetailsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.ClientSize = new System.Drawing.Size(1168, 780);
            this.Controls.Add(this.reviewsPanel);
            this.Controls.Add(this.saveRatingButton);
            this.Controls.Add(this.watchlistButton);
            this.Controls.Add(this.separatorLabel);
            this.Controls.Add(this.reviewsLabel);
            this.Controls.Add(this.numericUpDown1);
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
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Media Details";
            ((System.ComponentModel.ISupportInitialize)(this.posterPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox posterPictureBox;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label mediaInfoLabel;
        private System.Windows.Forms.Label averageRatingLabel;
        private System.Windows.Forms.Label synopsisTextLabel;
        private System.Windows.Forms.Button favoriteButton;
        private System.Windows.Forms.Label ratingLabel;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Label reviewsLabel;
        private System.Windows.Forms.Panel separatorLabel;
        private System.Windows.Forms.Button watchlistButton;
        private System.Windows.Forms.Button saveRatingButton;
        private System.Windows.Forms.Panel reviewsPanel;
    }
}