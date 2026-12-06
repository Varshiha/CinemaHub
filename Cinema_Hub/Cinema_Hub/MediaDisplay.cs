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
    public partial class MediaDisplay : UserControl
    {
        private Media media;
        public MediaDisplay()
        {
            InitializeComponent();
        }
        //call the first constructor and then this constructor

        public MediaDisplay(Media media) : this()
        {
            this.media = media;
            titleLabel.Text = media.Title;
            genreYearLabel.Text = $"{media.Genre} • {media.ReleaseYear}";
            LoadPoster();
            LoadAverageRating();

        }
        public void LoadPoster()
        {
            if (string.IsNullOrWhiteSpace(media.PosterPath))
            {
                posterPictureBox.Image = null;
                return;
            }

            string posterPath = Path.Combine(Application.StartupPath, media.PosterPath);
            if(File.Exists(posterPath))
            {
                using(Image image = Image.FromFile(posterPath))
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
            using (var db = new CinemaHubEntities())
            {
                Media selectedMedia = db.Media.Find(media.MediaId);

                if (selectedMedia != null && selectedMedia.Ratings.Any())
                {
                    double average = selectedMedia.Ratings.Average(r => r.Score);

                    averageRatingLabel.Text = $"★ {average:F1}/10";
                }
                else
                {
                    averageRatingLabel.Text = "Not rated yet";
                }
            }
        }

        private void viewDetailsButton_Click(object sender, EventArgs e)
        {
            using(MediaDetailsForm detailsForm = new MediaDetailsForm(media))
            {
                detailsForm.ShowDialog();
            }
            LoadAverageRating();
        }

        private void MediaDisplay_Load(object sender, EventArgs e)
        {

        }



       
    }
}
