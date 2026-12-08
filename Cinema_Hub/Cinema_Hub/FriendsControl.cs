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

            headerPanel.Dock = DockStyle.Top;
            friendsPanel.Dock = DockStyle.Fill;

            friendsPanel.BringToFront();
            headerPanel.SendToBack();
            currentUser = UserSession.getCurrentUser();

            friendsListView.View = View.Details;
            friendsListView.Columns.Clear();
            friendsListView.Columns.Add(Messages.Username, 400);
            friendsListView.FullRowSelect = true;
            friendsListView.MultiSelect = false;
            friendsListView.HideSelection = false;

            searchResultLabel.ForeColor = Color.FromArgb(200, 240, 240);
            searchResultLabel.Visible = true;

            searchButton.FlatStyle = FlatStyle.Flat;
            searchButton.ForeColor = Color.White;
            searchButton.FlatAppearance.BorderSize = 0;

            addFriendButton.FlatStyle = FlatStyle.Flat;
            addFriendButton.ForeColor = Color.White;
            addFriendButton.FlatAppearance.BorderSize = 0;

            removeFriendButton.FlatStyle = FlatStyle.Flat;
            removeFriendButton.ForeColor = Color.White;
            removeFriendButton.FlatAppearance.BorderSize = 0;

            friendsPanel.Resize += (sender, e) => AdjustLayout();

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

            DialogResult result = MessageBox.Show(
                Messages.ConfirmRemoveFriend,
                Messages.RemoveFriend,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                repository.RemoveFriend(userId, friendId);
                LoadFriends();
            }
        }

        private void AdjustLayout()
        {
            int margin = 25;
            int buttonWidth = 180;

            searchButton.Size = new Size(buttonWidth, 40);
            addFriendButton.Size = new Size(buttonWidth, 40);
            removeFriendButton.Size = new Size(buttonWidth, 40);

            int buttonX = friendsPanel.ClientSize.Width
                - buttonWidth - margin;

            searchButton.Location = new Point(buttonX, 20);
            searchResultLabel.Location = new Point(margin, 30);

            friendCountLabel.Location = new Point(margin, 100);

            friendsListView.Location = new Point(margin, 145);

            friendsListView.Size = new Size(
                Math.Max(0, buttonX - margin - 20),
                Math.Max(0, friendsPanel.ClientSize.Height - 170));

            addFriendButton.Location = new Point(buttonX, 80);
            removeFriendButton.Location = new Point(buttonX, 145);

            if (friendsListView.Columns.Count > 0)
            {
                friendsListView.Columns[0].Width =
                    Math.Max(0, friendsListView.ClientSize.Width - 25);
            }
        }
    }
}