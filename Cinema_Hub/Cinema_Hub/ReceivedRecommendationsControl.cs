using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Cinema_Hub.Data;
using Cinema_Hub.Localization;

namespace Cinema_Hub
{
    public partial class ReceivedRecommendationsControl : UserControl
    {
        private int userId = UserSession.UserId;
        public ReceivedRecommendationsControl()
        {
            InitializeComponent();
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
            recommendationListView.Width = Math.Max(0, ClientSize.Width - 80);
            recommendedMediaListView.Width = Math.Max(0, ClientSize.Width - 80);
            recommendedMediaListView.Height = Math.Max(0, ClientSize.Height - recommendedMediaListView.Top - 40);
        }

        private void ReceivedRecommendationsControl_Resize(object sender, EventArgs e)
        {
            AdjustLayout();
        }
    }
}