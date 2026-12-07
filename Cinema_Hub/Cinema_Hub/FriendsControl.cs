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
    public partial class FriendsControl : UserControl
    {
        User currentUser;
        private FriendsRepository repository = new FriendsRepository();
        private int userId = UserSession.UserId;
        private int selectedFriendId = 0;
        public FriendsControl()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }

            currentUser = UserSession.getCurrentUser();
            
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            string username = usernameTextBox.Text.Trim();
            selectedFriendId = 0;
            addFriendButton.Enabled = false;
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Enter a username.");
                return;
            }
            var friend = repository.SearchUser(username);
            if (friend == null)
            {
                searchResultLabel.Text = "User not found.";
                return;
            }
            if (friend.UserId == userId)
            {
                searchResultLabel.Text = "You cannot add yourself.";
                return;
            }
            selectedFriendId = friend.UserId;
            searchResultLabel.Text = friend.Username;
            addFriendButton.Enabled = true;
        }

        private void addFriendButton_Click(object sender, EventArgs e)
        {
            if (selectedFriendId == 0) { MessageBox.Show("Search for a user first."); return; }
            try
            {
                repository.AddFriend(userId, selectedFriendId);
                MessageBox.Show("Friend added successfully."); selectedFriendId = 0; usernameTextBox.Clear(); searchResultLabel.Text = ""; addFriendButton.Enabled = false;
                LoadFriends();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        public void LoadFriends()
        {
            friendsListView.Items.Clear();
            var friends = repository.GetFriends(userId);
            foreach (var friend in friends)
            {
                ListViewItem item = new ListViewItem(friend.Username);
                item.Tag = friend.UserId;
                friendsListView.Items.Add(item);
            }
            friendCountLabel.Text = $"My Friends ({friends.Count})";
        }

        private void removeFriendButton_Click(object sender, EventArgs e)
        {
            if (friendsListView.SelectedItems.Count == 0) { MessageBox.Show("Select a friend first."); return; }
            int friendId = (int)friendsListView.SelectedItems[0].Tag; DialogResult result = MessageBox.Show("Are you sure you want to remove this friend?", "Remove Friend", MessageBoxButtons.YesNo, MessageBoxIcon.Question); if (result == DialogResult.Yes)
            {
                repository.RemoveFriend(userId, friendId); LoadFriends();
            }
        }
    }
}

