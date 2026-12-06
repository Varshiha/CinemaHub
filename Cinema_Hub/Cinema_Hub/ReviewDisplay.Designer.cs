namespace Cinema_Hub
{
    partial class ReviewDisplay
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
            this.separatorPanel = new System.Windows.Forms.Panel();
            this.usernameLabel = new System.Windows.Forms.Label();
            this.reviewDateLabel = new System.Windows.Forms.Label();
            this.reviewCommentLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // separatorPanel
            // 
            this.separatorPanel.BackColor = System.Drawing.Color.Turquoise;
            this.separatorPanel.Location = new System.Drawing.Point(31, 75);
            this.separatorPanel.Name = "separatorPanel";
            this.separatorPanel.Size = new System.Drawing.Size(889, 3);
            this.separatorPanel.TabIndex = 14;
            // 
            // usernameLabel
            // 
            this.usernameLabel.BackColor = System.Drawing.Color.Transparent;
            this.usernameLabel.Font = new System.Drawing.Font("Sitka Banner", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.usernameLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.usernameLabel.Location = new System.Drawing.Point(31, 12);
            this.usernameLabel.Name = "usernameLabel";
            this.usernameLabel.Size = new System.Drawing.Size(600, 60);
            this.usernameLabel.TabIndex = 15;
            this.usernameLabel.Text = "Username";
            this.usernameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // reviewDateLabel
            // 
            this.reviewDateLabel.BackColor = System.Drawing.Color.Transparent;
            this.reviewDateLabel.Font = new System.Drawing.Font("Sitka Banner", 8.099999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reviewDateLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.reviewDateLabel.Location = new System.Drawing.Point(660, 13);
            this.reviewDateLabel.Name = "reviewDateLabel";
            this.reviewDateLabel.Size = new System.Drawing.Size(271, 62);
            this.reviewDateLabel.TabIndex = 16;
            this.reviewDateLabel.Text = "Date";
            this.reviewDateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // reviewCommentLabel
            // 
            this.reviewCommentLabel.BackColor = System.Drawing.Color.Transparent;
            this.reviewCommentLabel.Font = new System.Drawing.Font("Times New Roman", 8.1F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reviewCommentLabel.ForeColor = System.Drawing.Color.White;
            this.reviewCommentLabel.Location = new System.Drawing.Point(31, 90);
            this.reviewCommentLabel.Name = "reviewCommentLabel";
            this.reviewCommentLabel.Size = new System.Drawing.Size(889, 90);
            this.reviewCommentLabel.TabIndex = 17;
            this.reviewCommentLabel.Text = "Sample review";
            // 
            // ReviewDisplay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(114)))), ((int)(((byte)(133)))));
            this.Controls.Add(this.reviewCommentLabel);
            this.Controls.Add(this.reviewDateLabel);
            this.Controls.Add(this.usernameLabel);
            this.Controls.Add(this.separatorPanel);
            this.Name = "ReviewDisplay";
            this.Size = new System.Drawing.Size(950, 222);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel separatorPanel;
        private System.Windows.Forms.Label usernameLabel;
        private System.Windows.Forms.Label reviewDateLabel;
        private System.Windows.Forms.Label reviewCommentLabel;
    }
}
