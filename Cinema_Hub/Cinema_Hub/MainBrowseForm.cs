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

            listControl = new ListControl();

            PrepareControl(listControl);
            PrepareControl(friendsControl);
            PrepareControl(userProfileControl);
            PrepareControl(viewReceivedRecommendationsControl);

            LoadGenres();
            LoadMediaDisplays();
        }

        private void PrepareControl(UserControl control)
        {
            Controls.Add(control);
            control.Dock = DockStyle.Fill;
            control.Hide();
        }

        private void HideAllContent()
        {
            headerPanel.Hide();
            mediaFlowLayoutPanel.Hide();
            libraryListView.Hide();
            listControl?.Hide();
            friendsControl?.Hide();
            userProfileControl?.Hide();
            viewReceivedRecommendationsControl?.Hide();
        }

        private void LoadMediaDisplays()
        {
            HideAllContent();
            headerPanel.Show();
            mediaFlowLayoutPanel.Show();
            mediaFlowLayoutPanel.BringToFront();
            headerPanel.SendToBack();
            mainMenuStrip.SendToBack();

            mediaFlowLayoutPanel.Controls.Clear();

            using (var db = new CinemaHubEntities())
            {
                List<Media> mediaList = db.Media.ToList();

                foreach (var media in mediaList)
                {
                    bool matchSearchText = media.Title.ToLower().Contains(searchTextBox.Text.ToLower());
                    bool matchGenre = genreComboBox.SelectedIndex <= 0 || MediaTranslation.TranslateGenre(media.Genre) == genreComboBox.Text;
                    bool matchesType = selectedMediaType == "All" || media.MediaType == selectedMediaType;

                    if (matchSearchText && matchGenre && matchesType)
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
            genreComboBox.Items.Add(Messages.AllGenres);

            using (var db = new CinemaHubEntities())
            {
                foreach (Media media in db.Media)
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
            CheckedMenuItems();
            allMediaToolStripMenuItem.Checked = true;
            selectedMediaType = "All";
            LoadMediaDisplays();
        }

        private void moviesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CheckedMenuItems();
            moviesToolStripMenuItem.Checked = true;
            selectedMediaType = "Movie";
            LoadMediaDisplays();
        }

        private void tVShowsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CheckedMenuItems();
            tVShowsToolStripMenuItem.Checked = true;
            selectedMediaType = "Series";
            LoadMediaDisplays();
        }

        private void LoadLibrary(string libraryType)
        {
            selectedLibraryType = libraryType;

            HideAllContent();

            libraryListView.Show();
            libraryListView.BringToFront();

            mainMenuStrip.SendToBack();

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
            CheckedMenuItems();
            favoritesToolStripMenuItem.Checked = true;
            LoadLibrary("Favorites");
        }

        private void watchlistToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CheckedMenuItems();
            watchlistToolStripMenuItem.Checked = true;
            LoadLibrary("Watchlist");
        }

        private void libraryListView_DoubleClick(object sender, EventArgs e)
        {
            if (libraryListView.SelectedItems.Count == 0)
            {
                return;
            }

            int mediaId = (int)libraryListView.SelectedItems[0].Tag;

            using (var db = new CinemaHubEntities())
            {
                Media media = db.Media.Find(mediaId);

                if (media != null)
                {
                    using (MediaDetailsForm detailsForm = new MediaDetailsForm(media))
                    {
                        detailsForm.ShowDialog();
                    }
                }
            }
            LoadLibrary(selectedLibraryType);
        }

        private void top10ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CheckedMenuItems();
            top10ToolStripMenuItem.Checked = true;

            HideAllContent();
            mediaFlowLayoutPanel.Show();
            mediaFlowLayoutPanel.BringToFront();
            mainMenuStrip.SendToBack();
            mediaFlowLayoutPanel.Controls.Clear();

            using (var db = new CinemaHubEntities())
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
        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CheckedMenuItems();
            UserSession.Logout();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void myProfileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CheckedMenuItems();
            myProfileToolStripMenuItem.Checked = true;
            HideAllContent();
            userProfileControl.Show();
            userProfileControl.BringToFront();
            mainMenuStrip.SendToBack();
        }

        private void recommendationListsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CheckedMenuItems();
            recommendationListsToolStripMenuItem.Checked = true;
            HideAllContent();
            listControl.LoadLists();
            listControl.Show();
            listControl.BringToFront();
            mainMenuStrip.SendToBack();
        }

        private void friendsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CheckedMenuItems();
            friendsToolStripMenuItem.Checked = true;
            HideAllContent();
            friendsControl.LoadFriends();
            friendsControl.Show();
            friendsControl.BringToFront();
            mainMenuStrip.SendToBack();
        }

        private void receivedRecommendationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CheckedMenuItems();
            receivedRecommendationsToolStripMenuItem.Checked = true;
            HideAllContent();
            viewReceivedRecommendationsControl.LoadReceivedRecommendations();
            viewReceivedRecommendationsControl.Show();
            viewReceivedRecommendationsControl.BringToFront();
            mainMenuStrip.SendToBack();
        }

        public void CheckedMenuItems()
        {
            allMediaToolStripMenuItem.Checked = false;
            moviesToolStripMenuItem.Checked = false;
            tVShowsToolStripMenuItem.Checked = false;
            watchlistToolStripMenuItem.Checked = false;
            favoritesToolStripMenuItem.Checked = false;
            recommendationListsToolStripMenuItem.Checked = false;
            friendsToolStripMenuItem.Checked = false;
            receivedRecommendationsToolStripMenuItem.Checked = false;
            top10ToolStripMenuItem.Checked = false;
            myProfileToolStripMenuItem.Checked = false;
            logoutToolStripMenuItem.Checked = false;
        }
    }
}