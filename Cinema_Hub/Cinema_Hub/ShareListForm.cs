using System;
using System.Drawing;
using System.Windows.Forms;

namespace Cinema_Hub
{
    public partial class ShareListForm : Form
    {
        private Label titleLabel;
        private Label listNameLabel;
        private Label selectFriendLabel;

        private ComboBox friendsComboBox;

        private Button sendButton;
        private Button cancelButton;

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
            DesignInterface();
        }

        public ShareListForm(int listId, string listName)
            : this()
        {
            this.listId = listId;

            listNameLabel.Text =
                "Selected list: " + listName;

            LoadFriends();
        }

        private void DesignInterface()
        {
            Text = "Share Recommendation";

            ClientSize = new Size(440, 240);

            StartPosition = FormStartPosition.CenterParent;

            FormBorderStyle = FormBorderStyle.FixedDialog;

            MaximizeBox = false;
            MinimizeBox = false;

            BackColor = Color.FromArgb(11, 19, 32);
            Font = new Font("Segoe UI", 11);

            // TITLE
            titleLabel = new Label();
            titleLabel.Text = "Share Recommendation";

            titleLabel.Font =
                new Font("Segoe UI", 18, FontStyle.Bold);

            titleLabel.ForeColor =
                Color.FromArgb(207, 247, 242);

            titleLabel.Location = new Point(20, 15);
            titleLabel.AutoSize = true;

            // SELECTED LIST
            listNameLabel = new Label();
            listNameLabel.Location = new Point(20, 65);
            listNameLabel.AutoSize = true;
            listNameLabel.ForeColor = Color.White;

            // SELECT FRIEND LABEL
            selectFriendLabel = new Label();
            selectFriendLabel.Text = "Select a friend:";
            selectFriendLabel.Location = new Point(20, 100);
            selectFriendLabel.AutoSize = true;

            selectFriendLabel.ForeColor =
                Color.FromArgb(90, 210, 201);

            // FRIENDS COMBOBOX
            friendsComboBox = new ComboBox();
            friendsComboBox.Location = new Point(20, 130);
            friendsComboBox.Size = new Size(400, 35);

            friendsComboBox.DropDownStyle =
                ComboBoxStyle.DropDownList;

            // SEND BUTTON
            sendButton = new Button();
            sendButton.Text = "Send";
            sendButton.Location = new Point(20, 190);
            sendButton.Size = new Size(195, 35);

            sendButton.BackColor =
                Color.FromArgb(11, 114, 133);

            sendButton.ForeColor = Color.White;
            sendButton.FlatStyle = FlatStyle.Flat;

            sendButton.Click += sendButton_Click;

            // CANCEL BUTTON
            cancelButton = new Button();
            cancelButton.Text = "Cancel";
            cancelButton.Location = new Point(225, 190);
            cancelButton.Size = new Size(195, 35);

            cancelButton.BackColor =
                Color.FromArgb(52, 69, 85);

            cancelButton.ForeColor = Color.White;
            cancelButton.FlatStyle = FlatStyle.Flat;

            cancelButton.DialogResult =
                DialogResult.Cancel;

            CancelButton = cancelButton;

            Controls.Add(titleLabel);
            Controls.Add(listNameLabel);
            Controls.Add(selectFriendLabel);
            Controls.Add(friendsComboBox);
            Controls.Add(sendButton);
            Controls.Add(cancelButton);
        }

        // LOAD FRIENDS INTO COMBOBOX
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

        // SEND RECOMMENDATION
        private void sendButton_Click(
            object sender, EventArgs e)
        {
            if (!(friendsComboBox.SelectedValue is int))
            {
                MessageBox.Show("Please select a friend.");
                return;
            }

            int receiverId =
                (int)friendsComboBox.SelectedValue;

            try
            {
                repository.SendRecommendation(
                    userId, listId, receiverId);

                MessageBox.Show(
                    "Recommendation sent successfully!");

                DialogResult = DialogResult.OK;

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}