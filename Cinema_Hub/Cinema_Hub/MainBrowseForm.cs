using Cinema_Hub.Data;
using Cinema_Hub.Localization;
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
        private int userId = UserSession.UserId;
        private string selectedLibraryType;
        private string selectedMediaType = "All";
        private ListControl listControl;

        public MainBrowseForm()
        {
            InitializeComponent();
            LoadMediaDisplays();
            LoadGenres();
            listControl = new ListControl();

            listControl.Dock = DockStyle.Fill;
            listControl.Visible = false;

            Controls.Add(listControl);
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
                    bool matchGenre = genreComboBox.SelectedIndex <= 0 || MediaTranslation.TranslateGenre(media.Genre) == genreComboBox.Text; 
                    bool matchesType = selectedMediaType == "All" || media.MediaType == selectedMediaType;
                    if (mathSearchText && matchGenre && matchesType)
                    {
                        MediaDisplay card = new MediaDisplay(media);
                        card.Margin = new Padding(15, 10, 15, 10);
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
                    string genre = MediaTranslation.TranslateGenre(media.Genre);
                    if (!genreComboBox.Items.Contains(genre))
                    {
                        genreComboBox.Items.Add(genre);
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
                var user = db.Users.Find(userId);

                if (user == null)
                {
                    MessageBox.Show(Messages.UserNotFound);
                    return;
                }

                List<Media> mediaList;

                if (libraryType == "Favorites")
                {
                    mediaList = user.Favorites.ToList();
                }
                else if (libraryType == "Watchlist")
                {
                    mediaList = user.Watchlist.ToList();
                }
                else
                {
                    MessageBox.Show(Messages.InvalidLibraryType);
                    return;
                }

                foreach (Media media in mediaList)
                {
                    ListViewItem item = new ListViewItem(media.Title);
                    item.SubItems.Add(MediaTranslation.TranslateGenre(media.Genre));
                    item.SubItems.Add(media.ReleaseYear.ToString());
                    item.SubItems.Add(MediaTranslation.TranslateMediaType(media.MediaType));

                    if (media.Ratings.Any())
                    {
                        double average = media.Ratings.Average(r => r.Score);
                        item.SubItems.Add($"{average:F1}/10");
                    }
                    else
                    {
                        item.SubItems.Add(Messages.NotRatedYet);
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

        private void libraryListView_DoubleClick(object sender, EventArgs e)
        {
            if(libraryListView.SelectedItems.Count == 0)
            {
                return;
            }
            int mediaId = (int)libraryListView.SelectedItems[0].Tag;
            using(var db = new CinemaHubEntities()) 
            {
                Media media = db.Media.Find(mediaId);
                if(media != null)
                {
                    using(MediaDetailsForm detailsForm = new MediaDetailsForm(media))
                    {
                        detailsForm.ShowDialog();
                    }
                }
            }
            LoadLibrary(selectedLibraryType);
        }

        private void LoadTop10()
        {
            libraryListView.Visible = false;
            mediaFlowLayoutPanel.Visible = true;
            mediaFlowLayoutPanel.BringToFront();
            mediaFlowLayoutPanel.Controls.Clear();

            using(var db = new CinemaHubEntities())
            {
                var top10Media = db.Media
                    .Where(m => m.Ratings.Any())
                    .OrderByDescending(m => m.Ratings.Average(r => r.Score))
                    .Take(10)
                    .ToList();
                foreach (var media in top10Media)
                {
                    MediaDisplay card = new MediaDisplay(media);
                    card.Margin = new Padding(15, 10, 15, 10);
                    mediaFlowLayoutPanel.Controls.Add(card);
                }
            }
        }

        private void top10ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadTop10();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserSession.Logout();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void myProfileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            headerPanel.Hide();
            mediaFlowLayoutPanel.Hide();
            listControl.Hide();
            libraryListView.Hide();
            viewReceivedRecommendationsControl.Hide();

            userProfileControl.BringToFront();
            userProfileControl.Dock = DockStyle.Fill; 
            userProfileControl.Visible = true;
            userProfileControl.Show();
        }

        private void recommendationListsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            headerPanel.Hide();
            mediaFlowLayoutPanel.Hide();
            listControl.Hide();
            libraryListView.Hide();
            userProfileControl.Hide();
            viewReceivedRecommendationsControl.Hide();

            listControl.LoadLists();
            listControl.BringToFront();
            listControl.Dock = DockStyle.Fill;
            listControl.Show();
        }


        private void friendsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            headerPanel.Hide();
            mediaFlowLayoutPanel.Hide();
            listControl.Hide();
            libraryListView.Hide();
            userProfileControl.Hide();
            
            friendsControl.LoadFriends();
            friendsControl.BringToFront();
            friendsControl.Dock = DockStyle.Fill;
            friendsControl.Show();
        }

        private void receivedRecommendationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            headerPanel.Hide();
            mediaFlowLayoutPanel.Hide();
            listControl.Hide();
            libraryListView.Hide();
            userProfileControl.Hide();
            
           
            viewReceivedRecommendationsControl.BringToFront();
            viewReceivedRecommendationsControl.Dock = DockStyle.Fill;
            viewReceivedRecommendationsControl.LoadReceivedRecommendations(); 
            viewReceivedRecommendationsControl.Show();
          
        }
    }
}
