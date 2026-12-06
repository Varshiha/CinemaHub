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
        private int userId = 1; //temp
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
                User user = db.Users.Find(userId);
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
                User user = db.Users.Find(userId);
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
                User user = db.Users.Find(userId);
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
                User user = db.Users.Find(userId);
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
    }
}
