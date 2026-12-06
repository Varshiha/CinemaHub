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
    public partial class MainBrowseForm : Form
    {
        private int userId = 1;
        private string selectedLibraryType;
        private string selectedMediaType = "All";
        public MainBrowseForm()
        {
            InitializeComponent();
            LoadMediaDisplays();
            LoadGenres();
        }

        private void LoadMediaDisplays()
        {
            libraryListView.Visible = false;
            mediaFlowLayoutPanel.Visible = true;
            mediaFlowLayoutPanel.BringToFront();
            mediaFlowLayoutPanel.Controls.Clear();
            using (var db = new CinemaHubEntities())
            {
                List<Media> mediaList = db.Media.ToList();
                foreach (var media in mediaList)
                {
                    bool mathSearchText = media.Title.ToLower().Contains(searchTextBox.Text.ToLower());
                    bool matchGenre = genreComboBox.SelectedIndex <=0 || media.Genre == genreComboBox.Text;
                    bool matchesType = selectedMediaType == "All" || media.MediaType == selectedMediaType;
                    if (mathSearchText && matchGenre && matchesType)
                    {
                        MediaDisplay card = new MediaDisplay(media);
                        mediaFlowLayoutPanel.Controls.Add(card);
                    }
                }
            }
        }

        private void searchTextBox_TextChanged(object sender, EventArgs e)
        {
            LoadMediaDisplays();
        }

        private void LoadGenres()
        {
            genreComboBox.Items.Clear();
            genreComboBox.Items.Add("All Genres");
            using (var db = new CinemaHubEntities())
            {
                foreach(Media media in db.Media)
                {
                    if(!genreComboBox.Items.Contains(media.Genre))
                    {
                        genreComboBox.Items.Add(media.Genre);
                    }
                }
            }
            genreComboBox.SelectedIndex = 0;
        }

        private void genreComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadMediaDisplays();
        }

        private void allMediaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            selectedMediaType = "All";
            LoadMediaDisplays();
        }

        private void moviesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            selectedMediaType = "Movie";
            LoadMediaDisplays();
        }

        private void tVShowsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            selectedMediaType = "Series";
            LoadMediaDisplays();
        }

        private void LoadLibrary(string libraryType)
        {
            selectedLibraryType = libraryType;
            mediaFlowLayoutPanel.Visible = false;
            libraryListView.Visible = true;
            libraryListView.BringToFront();
            libraryListView.Items.Clear();

            using (var db = new CinemaHubEntities())
            {
                User user = db.Users.Find(userId);
                if(user == null)
                {
                    MessageBox.Show("User not found.");
                    return;
                }
                List<Media> mediaList;
                if(libraryType == "Favorites")
                {
                    mediaList = user.Favorites.ToList();
                }
                else if (libraryType == "Watchlist")
                {
                    mediaList = user.Watchlist.ToList();
                }
                else
                {
                    MessageBox.Show("Invalid library type.");
                    return;
                }

                foreach(Media media in mediaList)
                {
                    ListViewItem item = new ListViewItem(media.Title);
                    item.SubItems.Add(media.Genre);
                    item.SubItems.Add(media.ReleaseYear.ToString());
                    item.SubItems.Add(media.MediaType);

                    if (media.Ratings.Any())
                    {
                        double average = media.Ratings.Average(r => r.Score);
                        item.SubItems.Add($"{average:F1}/10");
                    }
                    else
                    {
                        item.SubItems.Add("Not rated yet");
                    }

                    item.Tag = media.MediaId;
                    libraryListView.Items.Add(item);

                }

            }
        }

        private void favoritesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadLibrary("Favorites");
        }

        private void watchlistToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadLibrary("Watchlist");
        }
    }
}
