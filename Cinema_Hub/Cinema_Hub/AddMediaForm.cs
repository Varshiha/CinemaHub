using Cinema_Hub.Localization;
using System;
using System.Windows.Forms;

namespace Cinema_Hub
{
    public partial class AddMediaForm : Form
    {
        private ListRepository repository = new ListRepository();
        private int userId = UserSession.UserId;
        private int listId;

        public AddMediaForm()
        {
            InitializeComponent();
        }

        public AddMediaForm(int listId) : this()
        {
            this.listId = listId;
            LoadMedia();
        }

        private void LoadMedia()
        {
            mediaListBox.DisplayMember = "Title";
            mediaListBox.ValueMember = "MediaId";
            mediaListBox.DataSource = repository.GetAllMedia();
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            if (!(mediaListBox.SelectedValue is int))
            {
                MessageBox.Show(Messages.SelectMedia);
                return;
            }

            int mediaId = (int)mediaListBox.SelectedValue;

            try
            {
                repository.AddMediaToList(userId, listId, mediaId);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
