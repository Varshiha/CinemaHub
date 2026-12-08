using Cinema_Hub.Localization;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Cinema_Hub
{
    public partial class ListControl : UserControl
    {
        private ListRepository repository = new ListRepository();

        private int userId
        {
            get { return UserSession.UserId; }
        }

        public ListControl()
        {
            InitializeComponent();

            personalListsListBox.IntegralHeight = false;
            personalListsListBox.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            listMediaListView.SizeChanged += (sender, e) =>
            {
                personalListsListBox.Height = listMediaListView.Height;
            };

            personalListsListBox.Height = listMediaListView.Height;
        }

        private void createListButton_Click(object sender, EventArgs e)
        {
            string listName = listNameTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(listName))
            {
                MessageBox.Show(Messages.ListNameRequired);
                return;
            }

            if (listName.Length > 100)
            {
                MessageBox.Show(Messages.ListNameTooLong);
                return;
            }

            try
            {
                repository.CreateList(userId, listName);

                listNameTextBox.Clear();

                LoadLists();

                MessageBox.Show(Messages.ListCreated);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void LoadLists()
        {
            personalListsListBox.DataSource = null;

            personalListsListBox.DisplayMember = "ListName";
            personalListsListBox.ValueMember = "ListId";

            personalListsListBox.DataSource =
                repository.GetLists(userId);

            LoadListMedia();
        }

        private void personalListsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadListMedia();
        }

        private void LoadListMedia()
        {
            listMediaListView.Items.Clear();

            if (!(personalListsListBox.SelectedValue is int))
            {
                return;
            }

            int listId =
                (int)personalListsListBox.SelectedValue;

            try
            {
                var mediaList =
                    repository.GetListMedia(userId, listId);

                foreach (var media in mediaList)
                {
                    ListViewItem item =
                        new ListViewItem(media.Title);

                    item.SubItems.Add(
                        MediaTranslation.TranslateGenre(media.Genre));

                    item.SubItems.Add(
                        media.ReleaseYear.ToString());

                    item.Tag = media.MediaId;

                    listMediaListView.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void addMediaButton_Click(object sender, EventArgs e)
        {
            if (!(personalListsListBox.SelectedValue is int))
            {
                MessageBox.Show(Messages.SelectListFirst);
                return;
            }

            int listId = (int)personalListsListBox.SelectedValue;

            using (AddMediaForm form = new AddMediaForm(listId))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadListMedia();
                    MessageBox.Show(Messages.MediaAdded);
                }
            }
        }

        private void removeMediaButton_Click(object sender, EventArgs e)
        {
            if (!(personalListsListBox.SelectedValue is int))
            {
                MessageBox.Show(Messages.SelectListFirst);
                return;
            }

            if (listMediaListView.SelectedItems.Count == 0)
            {
                MessageBox.Show(Messages.SelectMediaToRemove);
                return;
            }

            int listId =
                (int)personalListsListBox.SelectedValue;

            int mediaId =
                (int)listMediaListView.SelectedItems[0].Tag;

            DialogResult result = MessageBox.Show(
                Messages.ConfirmRemoveMedia,
                Messages.RemoveMedia,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                repository.RemoveMediaFromList(
                    userId, listId, mediaId);

                LoadListMedia();

                MessageBox.Show(Messages.MediaRemoved);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void deleteListButton_Click(object sender, EventArgs e)
        {
            if (!(personalListsListBox.SelectedValue is int))
            {
                MessageBox.Show(Messages.SelectListToDelete);
                return;
            }

            int listId =
                (int)personalListsListBox.SelectedValue;

            DialogResult result = MessageBox.Show(
                Messages.ConfirmDeleteList,
                Messages.DeleteList,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                repository.DeleteList(userId, listId);

                LoadLists();

                MessageBox.Show(Messages.ListDeleted);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void shareListButton_Click(object sender, EventArgs e)
        {
            if (!(personalListsListBox.SelectedValue is int))
            {
                MessageBox.Show(Messages.SelectListFirst);
                return;
            }

            int listId =
                (int)personalListsListBox.SelectedValue;

            string listName =
                personalListsListBox.GetItemText(
                    personalListsListBox.SelectedItem);

            try
            {
                var media =
                    repository.GetListMedia(userId, listId);

                if (media.Count == 0)
                {
                    MessageBox.Show(Messages.EmptyList);
                    return;
                }

                using (ShareListForm form =
                    new ShareListForm(listId, listName))
                {
                    form.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}