using Cinema_Hub.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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
            reviewDateLabel.Text = review.ReviewDate.ToString("MMMM dd, yyyy");
            reviewCommentLabel.Text = review.ReviewText;
            MessageBox.Show(review.ReviewText);

            reviewCommentLabel.Visible = true;
            reviewCommentLabel.ForeColor = Color.White;
            reviewCommentLabel.AutoSize = false;
            reviewCommentLabel.Size = new Size(Width - 40, 80);
            reviewCommentLabel.Location = new Point(20, 70);
            reviewCommentLabel.BringToFront();
        }
    }
}
