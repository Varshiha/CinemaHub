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
            friendsPanel.BringToFront();
            headerPanel.SendToBack();
            currentUser = UserSession.getCurrentUser();
            friendsListView.Columns.Clear();
            friendsListView.Columns.Add(Messages.Username, 400);
            AdjustLayout();
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            string username = usernameTextBox.Text.Trim();
            selectedFriendId = 0;
            addFriendButton.Enabled = false;

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show(Messages.EnterUsername);
                return;
            }

            var friend = repository.SearchUser(username);

            if (friend == null)
            {
                searchResultLabel.Text = Messages.UserNotFound;
                return;
            }

            if (friend.UserId == userId)
            {
                searchResultLabel.Text = Messages.CannotAddYourself;
                return;
            }

            selectedFriendId = friend.UserId;
            searchResultLabel.Text = friend.Username;
            addFriendButton.Enabled = true;
        }

        private void addFriendButton_Click(object sender, EventArgs e)
        {
            if (selectedFriendId == 0)
            {
                MessageBox.Show(Messages.SearchUserFirst);
                return;
            }

            try
            {
                repository.AddFriend(userId, selectedFriendId);

                MessageBox.Show(Messages.FriendAdded);

                selectedFriendId = 0;
                usernameTextBox.Clear();
                searchResultLabel.Text = "";
                addFriendButton.Enabled = false;

                LoadFriends();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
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

            friendCountLabel.Text = string.Format(
                Messages.MyFriends, friends.Count);
        }

        private void removeFriendButton_Click(object sender, EventArgs e)
        {
            if (friendsListView.SelectedItems.Count == 0)
            {
                MessageBox.Show(Messages.SelectFriend);
                return;
            }

            int friendId = (int)friendsListView.SelectedItems[0].Tag;

            DialogResult result = MessageBox.Show(Messages.ConfirmRemoveFriend, Messages.RemoveFriend,MessageBoxButtons.YesNo,MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                repository.RemoveFriend(userId, friendId);
                LoadFriends();
            }
        }

        private void AdjustLayout()
        {
            if (friendsListView.Columns.Count > 0)
            {
                friendsListView.Columns[0].Width =
                    Math.Max(0, friendsListView.ClientSize.Width - 25);
            }
        }
    }
}