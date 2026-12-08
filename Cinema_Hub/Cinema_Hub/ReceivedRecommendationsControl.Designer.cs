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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReceivedRecommendationsControl));
            this.recommendationListView = new System.Windows.Forms.ListView();
            this.sentByCol = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lisNameCol = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.dateReceivedCol = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.recommendedMediaListView = new System.Windows.Forms.ListView();
            this.titleCol = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.genreCol = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.yearCol = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.mediaTypeCol = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.mediaLabel = new System.Windows.Forms.Label();
            this.receivedLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // recommendationListView
            // 
            resources.ApplyResources(this.recommendationListView, "recommendationListView");
            this.recommendationListView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.recommendationListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.sentByCol,
            this.lisNameCol,
            this.dateReceivedCol});
            this.recommendationListView.FullRowSelect = true;
            this.recommendationListView.HideSelection = false;
            this.recommendationListView.Name = "recommendationListView";
            this.recommendationListView.UseCompatibleStateImageBehavior = false;
            this.recommendationListView.View = System.Windows.Forms.View.Details;
            this.recommendationListView.SelectedIndexChanged += new System.EventHandler(this.recommendationListView_SelectedIndexChanged);
            // 
            // sentByCol
            // 
            resources.ApplyResources(this.sentByCol, "sentByCol");
            // 
            // lisNameCol
            // 
            resources.ApplyResources(this.lisNameCol, "lisNameCol");
            // 
            // dateReceivedCol
            // 
            resources.ApplyResources(this.dateReceivedCol, "dateReceivedCol");
            // 
            // recommendedMediaListView
            // 
            resources.ApplyResources(this.recommendedMediaListView, "recommendedMediaListView");
            this.recommendedMediaListView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.recommendedMediaListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.titleCol,
            this.genreCol,
            this.yearCol,
            this.mediaTypeCol});
            this.recommendedMediaListView.FullRowSelect = true;
            this.recommendedMediaListView.HideSelection = false;
            this.recommendedMediaListView.Name = "recommendedMediaListView";
            this.recommendedMediaListView.UseCompatibleStateImageBehavior = false;
            this.recommendedMediaListView.View = System.Windows.Forms.View.Details;
            // 
            // titleCol
            // 
            resources.ApplyResources(this.titleCol, "titleCol");
            // 
            // genreCol
            // 
            resources.ApplyResources(this.genreCol, "genreCol");
            // 
            // yearCol
            // 
            resources.ApplyResources(this.yearCol, "yearCol");
            // 
            // mediaTypeCol
            // 
            resources.ApplyResources(this.mediaTypeCol, "mediaTypeCol");
            // 
            // mediaLabel
            // 
            resources.ApplyResources(this.mediaLabel, "mediaLabel");
            this.mediaLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.mediaLabel.Name = "mediaLabel";
            // 
            // receivedLabel
            // 
            resources.ApplyResources(this.receivedLabel, "receivedLabel");
            this.receivedLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.receivedLabel.Name = "receivedLabel";
            // 
            // ReceivedRecommendationsControl
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(32)))));
            this.Controls.Add(this.recommendedMediaListView);
            this.Controls.Add(this.receivedLabel);
            this.Controls.Add(this.mediaLabel);
            this.Controls.Add(this.recommendationListView);
            this.Name = "ReceivedRecommendationsControl";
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
