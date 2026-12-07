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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MediaDisplay));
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
            resources.ApplyResources(this.posterPictureBox, "posterPictureBox");
            this.posterPictureBox.Name = "posterPictureBox";
            this.posterPictureBox.TabStop = false;
            // 
            // titleLabel
            // 
            this.titleLabel.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.titleLabel, "titleLabel");
            this.titleLabel.Name = "titleLabel";
            // 
            // genreYearLabel
            // 
            this.genreYearLabel.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.genreYearLabel, "genreYearLabel");
            this.genreYearLabel.Name = "genreYearLabel";
            // 
            // averageRatingLabel
            // 
            this.averageRatingLabel.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.averageRatingLabel, "averageRatingLabel");
            this.averageRatingLabel.Name = "averageRatingLabel";
            // 
            // viewDetailsButton
            // 
            this.viewDetailsButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.viewDetailsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.viewDetailsButton.FlatAppearance.BorderSize = 0;
            this.viewDetailsButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(210)))), ((int)(((byte)(201)))));
            resources.ApplyResources(this.viewDetailsButton, "viewDetailsButton");
            this.viewDetailsButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.viewDetailsButton.Name = "viewDetailsButton";
            this.viewDetailsButton.UseVisualStyleBackColor = false;
            this.viewDetailsButton.Click += new System.EventHandler(this.viewDetailsButton_Click);
            // 
            // MediaDisplay
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(114)))), ((int)(((byte)(133)))));
            this.Controls.Add(this.viewDetailsButton);
            this.Controls.Add(this.averageRatingLabel);
            this.Controls.Add(this.genreYearLabel);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.posterPictureBox);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.Name = "MediaDisplay";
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
