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
using System.IO;

namespace Cinema_Hub
{
    public partial class MediaDetailsForm : Form
    {
        private Media media;
        private int userId = UserSession.UserId;
        public MediaDetailsForm()
        {
            InitializeComponent();
        }

        public MediaDetailsForm(Media media) : this()
        {
            this.media = media;
            titleLabel.Text = media.Title;
            mediaInfoLabel.Text = $"{media.Genre} • {media.ReleaseYear} • {media.MediaType}";
            synopsisTextLabel.Text = $"Synopsis: {media.Synopsis}";
            LoadPoster();
            LoadAverageRating();
            LoadFavoriteStatus();
            LoadWatchlistStatus();
            LoadUserRating();
            LoadReviews();
            LoadUserReview();
        }
        private void LoadPoster()
        {
            if (string.IsNullOrWhiteSpace(media.PosterPath))
            {
                posterPictureBox.Image = null;
                return;
            }

            string posterPath = Path.Combine(Application.StartupPath, media.PosterPath);
            if (File.Exists(posterPath))
            {
                using (Image image = Image.FromFile(posterPath))
                {
                    posterPictureBox.Image = new Bitmap(image);
                }
            }
            else
            {
                posterPictureBox.Image = null;
            }
        }

        private void LoadAverageRating()
        {
           using(var db = new CinemaHubEntities())
           {
               var ratings = db.Ratings.Where(r => r.MediaId == media.MediaId).ToList();
                if(ratings.Count > 0)
                {
                    double average = ratings.Average(r => r.Score);
                    averageRatingLabel.Text = $"★{average:F1}/10";
                }
                else
                {
                    averageRatingLabel.Text = "Not rated yet";
                }
            }
        }

        private void favoriteButton_Click(object sender, EventArgs e)
        {
            using(var db = new CinemaHubEntities())
            {
                var user = db.Users.Find(userId);
                Media selectedMedia = db.Media.Find(media.MediaId);
                if(user == null || selectedMedia == null)
                {
                    MessageBox.Show("User or media not found.");
                    return;
                }
                if (user.Favorites.Contains(selectedMedia))
                {
                    user.Favorites.Remove(selectedMedia);
                    favoriteButton.Text = "♡ Add to Favorites";
                }
                else
                {
                    user.Favorites.Add(selectedMedia);
                    favoriteButton.Text = " ♥ Remove from Favorites";
                }
                db.SaveChanges();
            }
        }

        private void watchlistButton_Click(object sender, EventArgs e)
        {
            using (var db = new CinemaHubEntities())
            {
                var user = db.Users.Find(userId);
                Media selectedMedia = db.Media.Find(media.MediaId);
                if (user == null || selectedMedia == null)
                {
                    MessageBox.Show("User or media not found.");
                    return;
                }
                if (user.Watchlist.Contains(selectedMedia))
                {
                    user.Watchlist.Remove(selectedMedia);
                    watchlistButton.Text = "+ Add to Watchlist";
                }
                else
                {
                    user.Watchlist.Add(selectedMedia);
                    watchlistButton.Text = " - Remove from Watchlist";
                }
                db.SaveChanges();
            }
        }
        private void LoadWatchlistStatus()
        {
            using (var db = new CinemaHubEntities())
            {
                var user = db.Users.Find(userId);
                Media selectedMedia = db.Media.Find(media.MediaId);
                if (user == null || selectedMedia == null)
                {
                    MessageBox.Show("User or media not found.");
                    return;
                }
                if (user.Watchlist.Contains(selectedMedia))
                {
                    watchlistButton.Text = " - Remove from Watchlist";
                }
                else
                {
                    watchlistButton.Text = "+ Add to Watchlist";
                }
            }
        }
        private void LoadFavoriteStatus()
        {
            using (var db = new CinemaHubEntities())
            {
                var user = db.Users.Find(userId);
                Media selectedMedia = db.Media.Find(media.MediaId);
                if (user == null || selectedMedia == null)
                {
                    MessageBox.Show("User or media not found.");
                    return;
                }
                if (user.Favorites.Contains(selectedMedia))
                {
                    favoriteButton.Text = " ♥ Remove from Favorites";
                }
                else
                {
                    favoriteButton.Text = "♡ Add to Favorites";
                }
            }   
        }

        private void saveRatingButton_Click(object sender, EventArgs e)
        {
            using(var db = new CinemaHubEntities())
            {
                int score = (int)ratingNumericUpDown.Value;
                Rating rating = db.Ratings.Find(userId, media.MediaId);
                if(rating == null)
                {
                    Rating newRating = new Rating
                    {
                        UserId = userId,
                        MediaId = media.MediaId,
                        Score = score
                    };
                    db.Ratings.Add(newRating);
                }
                else
                {
                    rating.Score = score;
                }
                db.SaveChanges();
                LoadAverageRating();
                MessageBox.Show("Rating saved successfully.");
            }
        }

        private void LoadUserRating()
        {
            using (var db = new CinemaHubEntities())
            {
                Rating rating = db.Ratings.Find(userId, media.MediaId);
                if (rating != null)
                {
                    ratingNumericUpDown.Value = rating.Score;
                }
                else
                {
                    ratingNumericUpDown.Value = 1;
                }
            }   
        }

        private void saveReviewButton_Click(object sender, EventArgs e)
        {
            string reviewText = reviewTextBox.Text.Trim();
            if(string.IsNullOrWhiteSpace(reviewText))
            {
                MessageBox.Show("Review cannot be empty.");
                return;
            } 
            
            using (var db = new CinemaHubEntities())
            {
                Review review = db.Reviews.FirstOrDefault(r => r.UserId == userId && r.MediaId == media.MediaId);
                if (review == null)
                {
                    Review newReview = new Review
                    {
                        UserId = userId,
                        MediaId = media.MediaId,
                        ReviewText = reviewText,
                        ReviewDate = DateTime.Now
                    };
                    db.Reviews.Add(newReview);
                }
                else
                {
                    review.ReviewText = reviewText;
                    review.ReviewDate = DateTime.Now;
                }
                db.SaveChanges();
            }
            MessageBox.Show("Review saved successfully.");
            LoadReviews();
            LoadUserReview();
        }

        private void LoadReviews()
        {
            reviewsFlowLayoutPanel.Controls.Clear();
            using (var db = new CinemaHubEntities())
            {
                var reviews = db.Reviews.Where(r => r.MediaId == media.MediaId).OrderByDescending(r => r.ReviewDate).ToList();
                foreach (var review in reviews)
                {
                    var user = db.Users.Find(review.UserId);
                    ReviewDisplay cardComment = new ReviewDisplay(review, user.Username);
                    reviewsFlowLayoutPanel.Controls.Add(cardComment);
                }
            }
        }

        private void LoadUserReview()
        {
            using (var db = new CinemaHubEntities())
            {
                Review review = db.Reviews.FirstOrDefault(
                    r => r.UserId == userId && r.MediaId == media.MediaId);

                if (review != null)
                {
                    reviewTextBox.Text = review.ReviewText;
                }
                else
                {
                    reviewTextBox.Clear();
                }
            }
        }

        private void deleteReviewButton_Click(object sender, EventArgs e)
        {
            using (var db = new CinemaHubEntities())
            {
                Review review = db.Reviews.FirstOrDefault(
                    r => r.UserId == userId && r.MediaId == media.MediaId);

                if (review == null)
                {
                    MessageBox.Show("You have no review to delete.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete your review?",
                    "Delete Review",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    db.Reviews.Remove(review);
                    db.SaveChanges();
                }
                else
                {
                    return;
                }
            }

            LoadReviews();
            LoadUserReview();

            MessageBox.Show("Review deleted successfully.");
        }
    }
}
