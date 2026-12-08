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
        }

        public void LoadReceivedRecommendations()
        {
            recommendationListView.Items.Clear();
            recommendedMediaListView.Items.Clear();

            using (var db = new CinemaHubEntities())
            {
                var recommendations = db.Recommendations.Where(r => r.ReceiverId == userId)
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
                if (list == null) return; foreach (var media in list.MediaItems)
                {
                    ListViewItem item = new ListViewItem(media.Title);
                    item.SubItems.Add(media.Genre);
                    item.SubItems.Add(media.ReleaseYear.ToString());
                    item.SubItems.Add(media.MediaType);
                    item.Tag = media.MediaId;
                    recommendedMediaListView.Items.Add(item);
                }
            }
        }
    }
}
