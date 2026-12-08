using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Cinema_Hub.Data;
using Cinema_Hub.Localization;

namespace Cinema_Hub
{
    public partial class ReceivedRecommendationsControl : UserControl
    {
        private int userId;

        public ReceivedRecommendationsControl()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }

            userId = UserSession.UserId;

            receivedLabel.ForeColor = Color.FromArgb(200, 240, 240);
            mediaLabel.ForeColor = Color.FromArgb(200, 240, 240);

            receivedLabel.AutoSize = true;
            mediaLabel.AutoSize = true;

            recommendationListView.BackColor = Color.FromArgb(20, 37, 54);
            recommendedMediaListView.BackColor = Color.FromArgb(20, 37, 54);

            recommendationListView.ForeColor = Color.White;
            recommendedMediaListView.ForeColor = Color.White;

            recommendationListView.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            recommendedMediaListView.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            Resize += (sender, e) => AdjustLayout();

            AdjustLayout();
        }

        public void LoadReceivedRecommendations()
        {
            recommendationListView.Items.Clear();
            recommendedMediaListView.Items.Clear();

            using (var db = new CinemaHubEntities())
            {
                var recommendations = db.Recommendations
                    .Where(r => r.ReceiverId == userId)
                    .OrderByDescending(r => r.SentDate).ToList();

                foreach (var recommendation in recommendations)
                {
                    var list = db.RecommendationLists.Find(recommendation.ListId);

                    if (list == null) continue;

                    var sender = db.Users.Find(list.UserId);

                    if (sender == null) continue;

                    ListViewItem item = new ListViewItem(sender.Username);

                    item.SubItems.Add(list.ListName);
                    item.SubItems.Add(recommendation.SentDate.ToString("d"));

                    item.Tag = recommendation.RecommendationId;
                    recommendationListView.Items.Add(item);
                }
            }
        }

        private void recommendationListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            recommendedMediaListView.Items.Clear();

            if (recommendationListView.SelectedItems.Count == 0)
            {
                return;
            }

            int recommendationId = (int)recommendationListView.SelectedItems[0].Tag;

            using (var db = new CinemaHubEntities())
            {
                var recommendation = db.Recommendations.Find(recommendationId);

                if (recommendation == null || recommendation.ReceiverId != userId)
                {
                    return;
                }

                var list = db.RecommendationLists.Find(recommendation.ListId);

                if (list == null) return;

                foreach (var media in list.MediaItems)
                {
                    ListViewItem item = new ListViewItem(media.Title);

                    item.SubItems.Add(MediaTranslation.TranslateGenre(media.Genre));
                    item.SubItems.Add(media.ReleaseYear.ToString());
                    item.SubItems.Add(MediaTranslation.TranslateMediaType(media.MediaType));

                    item.Tag = media.MediaId;
                    recommendedMediaListView.Items.Add(item);
                }
            }
        }

        private void AdjustLayout()
        {
            int margin = 25;
            int width = Math.Max(0, ClientSize.Width - 50);
            int height = Math.Max(0, ClientSize.Height - 160);

            receivedLabel.Location = new Point(margin, 20);

            recommendationListView.Location = new Point(margin, 65);
            recommendationListView.Size = new Size(width, height / 3);

            mediaLabel.Location = new Point(
                margin, recommendationListView.Bottom + 15);

            recommendedMediaListView.Location = new Point(
                margin, mediaLabel.Bottom + 10);

            recommendedMediaListView.Size = new Size(
                width,
                Math.Max(0, ClientSize.Height - recommendedMediaListView.Top - margin));

            int topWidth = Math.Max(0, recommendationListView.ClientSize.Width - 25);

            sentByCol.Width = topWidth * 30 / 100;
            lisNameCol.Width = topWidth * 40 / 100;
            dateReceivedCol.Width = topWidth * 30 / 100;

            int bottomWidth = Math.Max(0, recommendedMediaListView.ClientSize.Width - 25);

            titleCol.Width = bottomWidth * 40 / 100;
            genreCol.Width = bottomWidth * 25 / 100;
            yearCol.Width = bottomWidth * 15 / 100;
            mediaTypeCol.Width = bottomWidth * 20 / 100;
        }
    }
}