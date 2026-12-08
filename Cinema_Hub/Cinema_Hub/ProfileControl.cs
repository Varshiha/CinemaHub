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
                welcomeLabel.Text = $"Welcome, {currentUser.Username}!";
                showListCount();
                usernameTextBox.Text = currentUser.Username;
                emailTextBox.Text = currentUser.Email;
                LoadProfileFriends();
            }
        }



        public void LoadProfileFriends() { profileFriendsListBox.Items.Clear(); var friends = repository.GetFriends(UserSession.UserId); foreach (var friend in friends) { profileFriendsListBox.Items.Add(friend.Username); } }

        public void showListCount()
        {
            //is it like the number of items in the list? or the number of lists?
            //we're gonna do the number of watchlists and the number of favorites

            using (var db = new CinemaHubEntities())
            {
                int watchlistCount = db.Users.First(u => u.UserId == currentUser.UserId).Watchlist.Count();
                int favoritesCount = db.Users.First(u => u.UserId == currentUser.UserId).Favorites.Count();
                watchListCountTextBox.Text = watchlistCount.ToString();
                favoritesCountTextBox.Text = favoritesCount.ToString();
            }
        }
    }
}
