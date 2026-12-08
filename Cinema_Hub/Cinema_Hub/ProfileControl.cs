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
using Cinema_Hub.Localization;

namespace Cinema_Hub
{
    public partial class ProfileControl : UserControl
    {
        User currentUser;
        private FriendsRepository repository = new FriendsRepository();

        public ProfileControl()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }

            currentUser = UserSession.getCurrentUser();

            if (currentUser != null)
            {
                welcomeLabel.Text = string.Format(
                    Messages.WelcomeUser, currentUser.Username);

                showListCount();
                usernameTextBox.Text = currentUser.Username;
                emailTextBox.Text = currentUser.Email;
                LoadProfileFriends();
            }

            AdjustLayout();
            Resize += (s, e) => AdjustLayout();
        }

        public void LoadProfileFriends()
        {
            profileFriendsListBox.Items.Clear();

            var friends = repository.GetFriends(UserSession.UserId);

            foreach (var friend in friends)
            {
                profileFriendsListBox.Items.Add(friend.Username);
            }
        }

        public void showListCount()
        {
            using (var db = new CinemaHubEntities())
            {
                int watchlistCount = db.Users
                    .First(u => u.UserId == currentUser.UserId)
                    .Watchlist.Count();

                int favoritesCount = db.Users
                    .First(u => u.UserId == currentUser.UserId)
                    .Favorites.Count();

                watchListCountTextBox.Text = watchlistCount.ToString();
                favoritesCountTextBox.Text = favoritesCount.ToString();
            }
        }

        private void AdjustLayout()
        {
            int w = ClientSize.Width;
            int h = ClientSize.Height;

            if (w < 650 || h < 350)
                return;

            int sideWidth = w / 3;
            int leftWidth = w - sideWidth - 90;

            welcomeLabel.AutoSize = false;
            welcomeLabel.SetBounds(30, 30, leftWidth, 70);
            welcomeLabel.TextAlign = ContentAlignment.MiddleLeft;
            welcomeLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);

            usernameLabel.Location = new Point(30, 150);
            usernameTextBox.SetBounds(30, 185, leftWidth, 40);

            emailLabel.Location = new Point(30, 260);
            emailTextBox.SetBounds(30, 295, leftWidth, 40);

            sideInfoPanel.Dock = DockStyle.None;
            sideInfoPanel.SetBounds(w - sideWidth - 30, 30, sideWidth, h - 60);

            groupBox2.SetBounds(0, 0, sideWidth, 100);
            groupBox3.SetBounds(0, 120, sideWidth, 100);
            groupBox1.SetBounds(0, 240, sideWidth, h - 300);

            watchListCountTextBox.SetBounds(15, 35, sideWidth - 30, 40);
            favoritesCountTextBox.SetBounds(15, 35, sideWidth - 30, 40);

            profileFriendsListBox.IntegralHeight = false;

            profileFriendsListBox.SetBounds(
                15, 35, sideWidth - 30, groupBox1.Height - 50);

            profileFriendsListBox.BackColor = Color.FromArgb(20, 37, 54);
            profileFriendsListBox.ForeColor = Color.White;
        }
    }
}