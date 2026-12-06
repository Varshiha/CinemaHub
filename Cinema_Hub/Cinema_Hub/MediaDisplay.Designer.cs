namespace Cinema_Hub
{
    partial class MediaDisplay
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
            this.posterPictureBox = new System.Windows.Forms.PictureBox();
            this.titleLabel = new System.Windows.Forms.Label();
            this.genreYearLabel = new System.Windows.Forms.Label();
            this.averageRatingLabel = new System.Windows.Forms.Label();
            this.viewDetailsButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.posterPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // posterPictureBox
            // 
            this.posterPictureBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(114)))), ((int)(((byte)(133)))));
            this.posterPictureBox.Location = new System.Drawing.Point(20, 9);
            this.posterPictureBox.Name = "posterPictureBox";
            this.posterPictureBox.Size = new System.Drawing.Size(468, 644);
            this.posterPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.posterPictureBox.TabIndex = 0;
            this.posterPictureBox.TabStop = false;
            // 
            // titleLabel
            // 
            this.titleLabel.BackColor = System.Drawing.Color.Transparent;
            this.titleLabel.Font = new System.Drawing.Font("Sitka Banner", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.Location = new System.Drawing.Point(27, 656);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(458, 87);
            this.titleLabel.TabIndex = 1;
            this.titleLabel.Text = "Movie Title";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // genreYearLabel
            // 
            this.genreYearLabel.BackColor = System.Drawing.Color.Transparent;
            this.genreYearLabel.Font = new System.Drawing.Font("Sitka Banner", 9.900001F, System.Drawing.FontStyle.Bold);
            this.genreYearLabel.Location = new System.Drawing.Point(24, 721);
            this.genreYearLabel.Name = "genreYearLabel";
            this.genreYearLabel.Size = new System.Drawing.Size(461, 63);
            this.genreYearLabel.TabIndex = 2;
            this.genreYearLabel.Text = "Comedy | 2004";
            this.genreYearLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // averageRatingLabel
            // 
            this.averageRatingLabel.BackColor = System.Drawing.Color.Transparent;
            this.averageRatingLabel.Font = new System.Drawing.Font("Sitka Banner", 9.900001F, System.Drawing.FontStyle.Bold);
            this.averageRatingLabel.Location = new System.Drawing.Point(21, 774);
            this.averageRatingLabel.Name = "averageRatingLabel";
            this.averageRatingLabel.Size = new System.Drawing.Size(467, 68);
            this.averageRatingLabel.TabIndex = 3;
            this.averageRatingLabel.Text = "★ 8.5 / 10";
            this.averageRatingLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // viewDetailsButton
            // 
            this.viewDetailsButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.viewDetailsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.viewDetailsButton.FlatAppearance.BorderSize = 0;
            this.viewDetailsButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(210)))), ((int)(((byte)(201)))));
            this.viewDetailsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.viewDetailsButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewDetailsButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.viewDetailsButton.Location = new System.Drawing.Point(20, 855);
            this.viewDetailsButton.Name = "viewDetailsButton";
            this.viewDetailsButton.Size = new System.Drawing.Size(468, 77);
            this.viewDetailsButton.TabIndex = 4;
            this.viewDetailsButton.Text = "View Details";
            this.viewDetailsButton.UseVisualStyleBackColor = false;
            this.viewDetailsButton.Click += new System.EventHandler(this.viewDetailsButton_Click);
            // 
            // MediaDisplay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(114)))), ((int)(((byte)(133)))));
            this.Controls.Add(this.viewDetailsButton);
            this.Controls.Add(this.averageRatingLabel);
            this.Controls.Add(this.genreYearLabel);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.posterPictureBox);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.Margin = new System.Windows.Forms.Padding(18);
            this.Name = "MediaDisplay";
            this.Padding = new System.Windows.Forms.Padding(20);
            this.Size = new System.Drawing.Size(508, 946);
            this.Load += new System.EventHandler(this.MediaDisplay_Load);
            ((System.ComponentModel.ISupportInitialize)(this.posterPictureBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox posterPictureBox;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label genreYearLabel;
        private System.Windows.Forms.Label averageRatingLabel;
        private System.Windows.Forms.Button viewDetailsButton;
    }
}
