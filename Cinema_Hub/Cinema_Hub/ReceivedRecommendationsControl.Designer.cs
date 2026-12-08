namespace Cinema_Hub
{
    partial class ReceivedRecommendationsControl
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
            this.recommendationListView = new System.Windows.Forms.ListView();
            this.sentByCol = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lisNameCol = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.dateReceivedCol = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.recommendedMediaListView = new System.Windows.Forms.ListView();
            this.titleCol = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.genreCol = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.yearCol = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.mediaLabel = new System.Windows.Forms.Label();
            this.receivedLabel = new System.Windows.Forms.Label();
            this.mediaTypeCol = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SuspendLayout();
            // 
            // recommendationListView
            // 
            this.recommendationListView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.recommendationListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.sentByCol,
            this.lisNameCol,
            this.dateReceivedCol});
            this.recommendationListView.FullRowSelect = true;
            this.recommendationListView.HideSelection = false;
            this.recommendationListView.Location = new System.Drawing.Point(72, 98);
            this.recommendationListView.Name = "recommendationListView";
            this.recommendationListView.Size = new System.Drawing.Size(1094, 222);
            this.recommendationListView.TabIndex = 0;
            this.recommendationListView.UseCompatibleStateImageBehavior = false;
            this.recommendationListView.View = System.Windows.Forms.View.Details;
            this.recommendationListView.SelectedIndexChanged += new System.EventHandler(this.recommendationListView_SelectedIndexChanged);
            // 
            // sentByCol
            // 
            this.sentByCol.Text = "Sent By";
            this.sentByCol.Width = 303;
            // 
            // lisNameCol
            // 
            this.lisNameCol.Text = "List Name";
            this.lisNameCol.Width = 467;
            // 
            // dateReceivedCol
            // 
            this.dateReceivedCol.Text = "Date Received";
            this.dateReceivedCol.Width = 986;
            // 
            // recommendedMediaListView
            // 
            this.recommendedMediaListView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.recommendedMediaListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.titleCol,
            this.genreCol,
            this.yearCol,
            this.mediaTypeCol});
            this.recommendedMediaListView.FullRowSelect = true;
            this.recommendedMediaListView.HideSelection = false;
            this.recommendedMediaListView.Location = new System.Drawing.Point(72, 361);
            this.recommendedMediaListView.Name = "recommendedMediaListView";
            this.recommendedMediaListView.Size = new System.Drawing.Size(1094, 231);
            this.recommendedMediaListView.TabIndex = 1;
            this.recommendedMediaListView.UseCompatibleStateImageBehavior = false;
            this.recommendedMediaListView.View = System.Windows.Forms.View.Details;
            // 
            // titleCol
            // 
            this.titleCol.Text = "Title";
            this.titleCol.Width = 174;
            // 
            // genreCol
            // 
            this.genreCol.Text = "Genre";
            this.genreCol.Width = 118;
            // 
            // yearCol
            // 
            this.yearCol.Text = "Year";
            this.yearCol.Width = 967;
            // 
            // mediaLabel
            // 
            this.mediaLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mediaLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.mediaLabel.Location = new System.Drawing.Point(77, 361);
            this.mediaLabel.Name = "mediaLabel";
            this.mediaLabel.Size = new System.Drawing.Size(416, 53);
            this.mediaLabel.TabIndex = 2;
            // 
            // receivedLabel
            // 
            this.receivedLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.receivedLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.receivedLabel.Location = new System.Drawing.Point(74, 18);
            this.receivedLabel.Name = "receivedLabel";
            this.receivedLabel.Size = new System.Drawing.Size(661, 63);
            this.receivedLabel.TabIndex = 3;
            this.receivedLabel.Text = "Received Recommendations";
            // 
            // mediaTypeCol
            // 
            this.mediaTypeCol.Text = "Media Type";
            // 
            // ReceivedRecommendationsControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.Controls.Add(this.recommendedMediaListView);
            this.Controls.Add(this.receivedLabel);
            this.Controls.Add(this.mediaLabel);
            this.Controls.Add(this.recommendationListView);
            this.Name = "ReceivedRecommendationsControl";
            this.Size = new System.Drawing.Size(1238, 678);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView recommendationListView;
        private System.Windows.Forms.ListView recommendedMediaListView;
        private System.Windows.Forms.Label mediaLabel;
        private System.Windows.Forms.ColumnHeader sentByCol;
        private System.Windows.Forms.ColumnHeader lisNameCol;
        private System.Windows.Forms.ColumnHeader dateReceivedCol;
        private System.Windows.Forms.Label receivedLabel;
        private System.Windows.Forms.ColumnHeader titleCol;
        private System.Windows.Forms.ColumnHeader genreCol;
        private System.Windows.Forms.ColumnHeader yearCol;
        private System.Windows.Forms.ColumnHeader mediaTypeCol;
    }
}
