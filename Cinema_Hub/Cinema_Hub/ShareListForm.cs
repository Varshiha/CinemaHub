using Cinema_Hub.Localization;
using System;
using System.Windows.Forms;

namespace Cinema_Hub
{
    public partial class ShareListForm : Form
    {
        private int listId;

        private RecommendationsRepository repository =
            new RecommendationsRepository();

        private int userId
        {
            get { return UserSession.UserId; }
        }

        public ShareListForm()
        {
            InitializeComponent();
        }

        public ShareListForm(int listId, string listName) : this()
        {
            this.listId = listId;

            listNameLabel.Text = Messages.SelectedList + " " + listName;

            LoadFriends();
        }

        private void LoadFriends()
        {
            friendsComboBox.DataSource = null;

            friendsComboBox.DisplayMember = "Username";
            friendsComboBox.ValueMember = "UserId";

            friendsComboBox.DataSource =
                repository.GetFriends(userId);

            friendsComboBox.SelectedIndex = -1;

            sendButton.Enabled =
                friendsComboBox.Items.Count > 0;
        }

        private void sendButton_Click(object sender, EventArgs e)
        {
            if (!(friendsComboBox.SelectedValue is int))
            {
                MessageBox.Show(Messages.SelectFriend);
                return;
            }

            int receiverId = (int)friendsComboBox.SelectedValue;

            try
            {
                repository.SendRecommendation(
                    userId, listId, receiverId);

                MessageBox.Show(Messages.RecommendationSent);

                DialogResult = DialogResult.OK;

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {

        }
    }
}
