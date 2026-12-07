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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReviewDisplay));
            this.separatorPanel = new System.Windows.Forms.Panel();
            this.usernameLabel = new System.Windows.Forms.Label();
            this.reviewDateLabel = new System.Windows.Forms.Label();
            this.reviewCommentLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // separatorPanel
            // 
            this.separatorPanel.BackColor = System.Drawing.Color.Turquoise;
            resources.ApplyResources(this.separatorPanel, "separatorPanel");
            this.separatorPanel.Name = "separatorPanel";
            // 
            // usernameLabel
            // 
            this.usernameLabel.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.usernameLabel, "usernameLabel");
            this.usernameLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.usernameLabel.Name = "usernameLabel";
            // 
            // reviewDateLabel
            // 
            this.reviewDateLabel.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.reviewDateLabel, "reviewDateLabel");
            this.reviewDateLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.reviewDateLabel.Name = "reviewDateLabel";
            // 
            // reviewCommentLabel
            // 
            this.reviewCommentLabel.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.reviewCommentLabel, "reviewCommentLabel");
            this.reviewCommentLabel.ForeColor = System.Drawing.Color.White;
            this.reviewCommentLabel.Name = "reviewCommentLabel";
            // 
            // ReviewDisplay
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(114)))), ((int)(((byte)(133)))));
            this.Controls.Add(this.reviewCommentLabel);
            this.Controls.Add(this.reviewDateLabel);
            this.Controls.Add(this.usernameLabel);
            this.Controls.Add(this.separatorPanel);
            this.Name = "ReviewDisplay";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel separatorPanel;
        private System.Windows.Forms.Label usernameLabel;
        private System.Windows.Forms.Label reviewDateLabel;
        private System.Windows.Forms.Label reviewCommentLabel;
    }
}
