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
using Cinema_Hub.Localization;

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
            mediaInfoLabel.Text = $"{MediaTranslation.TranslateGenre(media.Genre)} • {media.ReleaseYear} • {MediaTranslation.TranslateMediaType(media.MediaType)}"; synopsisTextLabel.Text = $"{Messages.Synopsis}: {media.Synopsis}";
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
                    averageRatingLabel.Text = Messages.NotRatedYet;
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
                    MessageBox.Show(Messages.UserOrMediaNotFound);
                    return;
                }
                if (user.Favorites.Contains(selectedMedia))
                {
                    user.Favorites.Remove(selectedMedia);
                    favoriteButton.Text = Messages.AddToFavorites;
                }
                else
                {
                    user.Favorites.Add(selectedMedia);
                    favoriteButton.Text = Messages.RemoveFromFavorites;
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
                    MessageBox.Show(Messages.UserOrMediaNotFound);
                    return;
                }
                if (user.Watchlist.Contains(selectedMedia))
                {
                    user.Watchlist.Remove(selectedMedia);
                    watchlistButton.Text = Messages.AddToWatchlist;
                }
                else
                {
                    user.Watchlist.Add(selectedMedia);
                    watchlistButton.Text = Messages.RemoveFromWatchlist;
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
                    MessageBox.Show(Messages.UserOrMediaNotFound);
                    return;
                }
                if (user.Watchlist.Contains(selectedMedia))
                {
                    watchlistButton.Text = Messages.RemoveFromWatchlist;
                }
                else
                {
                    watchlistButton.Text = Messages.AddToWatchlist;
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
                    MessageBox.Show(Messages.UserOrMediaNotFound);
                    return;
                }
                if (user.Favorites.Contains(selectedMedia))
                {
                    favoriteButton.Text = Messages.RemoveFromFavorites;
                }
                else
                {
                    favoriteButton.Text = Messages.AddToFavorites;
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
                MessageBox.Show(Messages.RatingSaved);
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
                MessageBox.Show(Messages.ReviewEmpty);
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
                Review review = db.Reviews.FirstOrDefault(r => r.UserId == userId && r.MediaId == media.MediaId);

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
                Review review = db.Reviews.FirstOrDefault(r => r.UserId == userId && r.MediaId == media.MediaId);

                if (review == null)
                {
                    MessageBox.Show(Messages.NoReviewToDelete);
                    return;
                }

                DialogResult result = MessageBox.Show( Messages.ConfirmDeleteReview,Messages.DeleteReview,MessageBoxButtons.YesNo,MessageBoxIcon.Question);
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
            MessageBox.Show(Messages.ReviewDeleted);
        }

        

        private void MediaDetailsForm_Shown(object sender, EventArgs e)
        {
            this.Size = new Size(560, 570);
            this.CenterToScreen();
        }
    }
}
