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
            }
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            String newUsername = usernameTextBox.Text;
            String newPassword = passwordTextBox.Text;
            String newEmail = emailTextBox.Text;
            String confirmPassword = confirmPasswordTextBox.Text;

            if(newUsername == "" && newPassword == "" && newEmail == "" && confirmPassword == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;

            }

            if(newUsername != "")
            {
                if(Credentials.checkExistence(newUsername, null))
                {
                    MessageBox.Show("Username already exists.");
                    return;
                }
                if(!Credentials.checkUsername(newUsername))
                {
                    return;
                }
                else
                {
                    currentUser.Username = newUsername;
                    MessageBox.Show("Username updated successfully. \nNew username: " + newUsername);

                }
            }

            if(newEmail != "")
            {
                if (Credentials.checkExistence(null, newEmail))
                {
                    MessageBox.Show("Email already exists.");
                    return;
                }
                if (!Credentials.checkValidEmail(newEmail))
                {
                    return;
                }
                else
                {
                    currentUser.Email = newEmail;
                    MessageBox.Show("Email updated successfully. \nNew email: " + newEmail);

                }
            }

            if(newPassword != "")
            {
                if (!Credentials.checkValidPassword(newPassword))
                {
                    return;
                }
                if (!Credentials.checkValidConfirmPassword(newPassword, confirmPassword))
                {
                    return;
                }
                else if(newPassword == currentUser.PasswordHash)
                {
                    MessageBox.Show("New password cannot be the same as the old password.");
                    return;
                }
                else if(newPassword != confirmPassword)
                {
                    MessageBox.Show("Passwords do not match.");
                    return;
                }
                else
                {
                    currentUser.PasswordHash = newPassword;
                    MessageBox.Show("Password updated successfully.");
                }
            }

        }

       /* public void showFriends()
        {
            using (var db = new CinemaHubEntities())
            {
                var friends = db.Users.FriendsWithHigherId.Where(f => f.UserId == currentUser.UserId).ToList();
                friendsListBox.Items.Clear();
                foreach (var friend in friends)
                {
                    var friendUser = db.Users.FirstOrDefault(u => u.UserId == friend.FriendId);
                    if (friendUser != null)
                    {
                        friendsListBox.Items.Add(friendUser.Username);
                    }
                }
            }
        }*/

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
