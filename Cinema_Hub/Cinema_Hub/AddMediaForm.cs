using Cinema_Hub.Data;
using Cinema_Hub.Localization;
using System;
using System.Windows.Forms;

namespace Cinema_Hub
{
    public partial class AddMediaForm : Form
    {
        private ListRepository listRepository = new ListRepository();
        private int userId = UserSession.UserId;
        private int listId;

        public AddMediaForm()
        {
            InitializeComponent();
            mediaListBox.Height = addButton.Top - mediaListBox.Top - 15;
        }

        public AddMediaForm(int listId) : this()
        {
            this.listId = listId;
            LoadMedia();
        }

        private void LoadMedia()
        {
            mediaListBox.Items.Clear();
            mediaListBox.DisplayMember = "Title";
            foreach(var media in listRepository.GetAllMedia())
            {
                mediaListBox.Items.Add(media);
            }
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            if (mediaListBox.SelectedIndex == -1)
            {
                MessageBox.Show(Messages.SelectMedia);
                return;
            }

            Media selectedMedia = (Media)mediaListBox.SelectedItem;
            int mediaId = selectedMedia.MediaId;

            try
            {
                listRepository.AddMediaToList(userId, listId, mediaId);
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
