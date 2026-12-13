using Cinema_Hub.Data;
using System.Windows.Forms;
using System.Globalization;

namespace Cinema_Hub
{
    public partial class ReviewDisplay : UserControl
    {
        public ReviewDisplay()
        {
            InitializeComponent();
        }

        public ReviewDisplay(Review review, string username) : this()
        {
            usernameLabel.Text = username;
            reviewDateLabel.Text = review.ReviewDate.ToString("D", CultureInfo.CurrentCulture);
            reviewCommentLabel.Text = review.ReviewText;
        }
    }
}
