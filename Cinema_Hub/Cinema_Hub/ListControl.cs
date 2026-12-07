
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Cinema_Hub
{
    public partial class ListControl : UserControl
    {
        private Label myListsLabel;
        private Label listsHeadingLabel;
        private Label mediaHeadingLabel;

        private TextBox listNameTextBox;

        private Button createListButton;
        private Button deleteListButton;
        private Button addMediaButton;
        private Button removeMediaButton;
        private Button shareListButton;

        private ListBox personalListsListBox;
        private ListView listMediaListView;

        private ListRepository repository = new ListRepository();

        private int userId
        {
            get { return UserSession.UserId; }
        }

        // CONSTRUCTOR
        public ListControl()
        {
            InitializeComponent();
            DesignInterface();

            createListButton.Click += createListButton_Click;

            personalListsListBox.SelectedIndexChanged +=
                personalListsListBox_SelectedIndexChanged;

            addMediaButton.Click += addMediaButton_Click;
            removeMediaButton.Click += removeMediaButton_Click;
            deleteListButton.Click += deleteListButton_Click;
            shareListButton.Click += shareListButton_Click;
        }

        // ========================================
        // INTERFACE DESIGN
        // ========================================

        private void DesignInterface()
        {
            BackColor = Color.FromArgb(11, 19, 32);
            Font = new Font("Segoe UI", 11);
            Size = new Size(1000, 600);
            AutoSize = false;

            // MAIN HEADING
            myListsLabel = new Label();
            myListsLabel.Text = "My Personalized Lists";
            myListsLabel.Font = new Font(
                "Segoe UI", 22, FontStyle.Bold);

            myListsLabel.ForeColor =
                Color.FromArgb(207, 247, 242);

            myListsLabel.Location = new Point(25, 20);
            myListsLabel.AutoSize = true;

            // LIST NAME TEXTBOX
            listNameTextBox = new TextBox();
            listNameTextBox.Location = new Point(25, 85);
            listNameTextBox.Size = new Size(770, 35);
            listNameTextBox.MaxLength = 100;

            listNameTextBox.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right;

            // CREATE LIST BUTTON
            createListButton = CreateButton(
                "Create List", 810, 80, 165);

            createListButton.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;

            // LISTS HEADING
            listsHeadingLabel = new Label();
            listsHeadingLabel.Text = "My Lists";
            listsHeadingLabel.Location = new Point(25, 120);
            listsHeadingLabel.AutoSize = true;

            listsHeadingLabel.ForeColor =
                Color.FromArgb(90, 210, 201);

            // MEDIA HEADING
            mediaHeadingLabel = new Label();
            mediaHeadingLabel.Text = "Movies and TV Shows";
            mediaHeadingLabel.Location = new Point(315, 120);
            mediaHeadingLabel.AutoSize = true;

            mediaHeadingLabel.ForeColor =
                Color.FromArgb(90, 210, 201);

            // PERSONAL LISTS LISTBOX
            personalListsListBox = new ListBox();
            personalListsListBox.Location = new Point(25, 145);
            personalListsListBox.Size = new Size(270, 380);

            personalListsListBox.BackColor =
                Color.FromArgb(20, 37, 54);

            personalListsListBox.ForeColor = Color.White;
            personalListsListBox.IntegralHeight = false;

            personalListsListBox.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left;

            // MEDIA LISTVIEW
            listMediaListView = new ListView();
            listMediaListView.Location = new Point(315, 145);
            listMediaListView.Size = new Size(660, 380);

            listMediaListView.BackColor =
                Color.FromArgb(20, 37, 54);

            listMediaListView.ForeColor = Color.White;
            listMediaListView.View = View.Details;
            listMediaListView.FullRowSelect = true;
            listMediaListView.MultiSelect = false;
            listMediaListView.GridLines = false;
            listMediaListView.HideSelection = false;

            listMediaListView.Columns.Add("Title", 300);
            listMediaListView.Columns.Add("Genre", 200);
            listMediaListView.Columns.Add("Year", 100);

            listMediaListView.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            // DELETE LIST BUTTON
            deleteListButton = CreateButton(
                "Delete List", 25, 545, 270);

            deleteListButton.Anchor =
                AnchorStyles.Bottom | AnchorStyles.Left;

            // MEDIA ACTION BUTTON PANEL
            TableLayoutPanel mediaButtonsPanel =
                new TableLayoutPanel();

            mediaButtonsPanel.Location = new Point(315, 545);
            mediaButtonsPanel.Size = new Size(660, 35);

            mediaButtonsPanel.Anchor =
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            mediaButtonsPanel.ColumnCount = 3;
            mediaButtonsPanel.RowCount = 1;

            mediaButtonsPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.33F));

            mediaButtonsPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.33F));

            mediaButtonsPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.34F));

            mediaButtonsPanel.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            // ADD MEDIA BUTTON
            addMediaButton = CreateButton(
                "Add Media", 0, 0, 200);

            addMediaButton.Dock = DockStyle.Fill;
            addMediaButton.Margin = new Padding(0, 0, 5, 0);

            // REMOVE MEDIA BUTTON
            removeMediaButton = CreateButton(
                "Remove Media", 0, 0, 200);

            removeMediaButton.Dock = DockStyle.Fill;
            removeMediaButton.Margin = new Padding(5, 0, 5, 0);

            // SHARE LIST BUTTON
            shareListButton = CreateButton(
                "Share List", 0, 0, 200);

            shareListButton.Dock = DockStyle.Fill;
            shareListButton.Margin = new Padding(5, 0, 0, 0);

            shareListButton.BackColor =
                Color.FromArgb(26, 166, 183);

            // DESTRUCTIVE BUTTON COLOURS
            deleteListButton.BackColor =
                Color.FromArgb(135, 59, 72);

            removeMediaButton.BackColor =
                Color.FromArgb(135, 59, 72);

            // ADD BUTTONS TO PANEL
            mediaButtonsPanel.Controls.Add(
                addMediaButton, 0, 0);

            mediaButtonsPanel.Controls.Add(
                removeMediaButton, 1, 0);

            mediaButtonsPanel.Controls.Add(
                shareListButton, 2, 0);

            // ADD COMPONENTS
            Controls.Add(myListsLabel);
            Controls.Add(listsHeadingLabel);
            Controls.Add(mediaHeadingLabel);
            Controls.Add(listNameTextBox);
            Controls.Add(createListButton);
            Controls.Add(personalListsListBox);
            Controls.Add(listMediaListView);
            Controls.Add(deleteListButton);
            Controls.Add(mediaButtonsPanel);
        }

        // REUSABLE BUTTON DESIGN
        private Button CreateButton(
            string text, int x, int y, int width)
        {
            Button button = new Button();

            button.Text = text;
            button.Location = new Point(x, y);
            button.Size = new Size(width, 35);

            button.BackColor =
                Color.FromArgb(11, 114, 133);

            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;

            return button;
        }

        // ========================================
        // CREATE PERSONALIZED LIST
        // ========================================

        private void createListButton_Click(
            object sender, EventArgs e)
        {
            string listName = listNameTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(listName))
            {
                MessageBox.Show("Please enter a list name.");
                return;
            }

            if (listName.Length > 100)
            {
                MessageBox.Show(
                    "List name cannot exceed 100 characters.");

                return;
            }

            try
            {
                repository.CreateList(userId, listName);

                listNameTextBox.Clear();

                LoadLists();

                MessageBox.Show("List created successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ========================================
        // LOAD PERSONALIZED LISTS
        // ========================================

        public void LoadLists()
        {
            personalListsListBox.DataSource = null;

            personalListsListBox.DisplayMember = "ListName";
            personalListsListBox.ValueMember = "ListId";

            personalListsListBox.DataSource =
                repository.GetLists(userId);

            LoadListMedia();
        }

        // ========================================
        // SELECT A PERSONALIZED LIST
        // ========================================

        private void personalListsListBox_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadListMedia();
        }

        // ========================================
        // LOAD MEDIA INSIDE SELECTED LIST
        // ========================================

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

                    item.SubItems.Add(media.Genre);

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

        // ========================================
        // ADD MEDIA POPUP
        // ========================================

        private void addMediaButton_Click(
            object sender, EventArgs e)
        {
            if (!(personalListsListBox.SelectedValue is int))
            {
                MessageBox.Show("Please select a list first.");
                return;
            }

            int listId =
                (int)personalListsListBox.SelectedValue;

            try
            {
                using (Form popup = new Form())
                {
                    popup.Text = "Add Media";
                    popup.Size = new Size(600, 450);

                    popup.StartPosition =
                        FormStartPosition.CenterParent;

                    popup.BackColor =
                        Color.FromArgb(11, 19, 32);

                    popup.Font = new Font("Segoe UI", 11);
                    popup.MinimizeBox = false;
                    popup.MaximizeBox = false;
                    popup.ShowInTaskbar = false;

                    // AVAILABLE MEDIA
                    ListBox mediaListBox = new ListBox();

                    mediaListBox.Dock = DockStyle.Fill;
                    mediaListBox.DisplayMember = "Title";
                    mediaListBox.ValueMember = "MediaId";

                    mediaListBox.BackColor =
                        Color.FromArgb(20, 37, 54);

                    mediaListBox.ForeColor = Color.White;

                    mediaListBox.DataSource =
                        repository.GetAllMedia();

                    // BOTTOM BUTTON PANEL
                    Panel buttonPanel = new Panel();
                    buttonPanel.Dock = DockStyle.Bottom;
                    buttonPanel.Height = 50;

                    // ADD BUTTON
                    Button addButton = new Button();

                    addButton.Text = "Add Selected Media";
                    addButton.Dock = DockStyle.Fill;

                    addButton.BackColor =
                        Color.FromArgb(11, 114, 133);

                    addButton.ForeColor = Color.White;
                    addButton.FlatStyle = FlatStyle.Flat;

                    // CANCEL BUTTON
                    Button cancelButton = new Button();

                    cancelButton.Text = "Cancel";
                    cancelButton.Dock = DockStyle.Right;
                    cancelButton.Width = 120;
                    cancelButton.FlatStyle = FlatStyle.Flat;
                    cancelButton.ForeColor = Color.White;

                    cancelButton.BackColor =
                        Color.FromArgb(52, 69, 85);

                    cancelButton.DialogResult =
                        DialogResult.Cancel;

                    popup.CancelButton = cancelButton;

                    // ADD BUTTON EVENT
                    addButton.Click += (s, args) =>
                    {
                        if (!(mediaListBox.SelectedValue is int))
                        {
                            MessageBox.Show(
                                "Please select a movie or series.");

                            return;
                        }

                        int mediaId =
                            (int)mediaListBox.SelectedValue;

                        try
                        {
                            repository.AddMediaToList(
                                userId, listId, mediaId);

                            popup.DialogResult = DialogResult.OK;
                            popup.Close();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    };

                    buttonPanel.Controls.Add(addButton);
                    buttonPanel.Controls.Add(cancelButton);

                    popup.Controls.Add(mediaListBox);
                    popup.Controls.Add(buttonPanel);

                    // DISPLAY POPUP
                    if (popup.ShowDialog(this) == DialogResult.OK)
                    {
                        LoadListMedia();

                        MessageBox.Show(
                            "Media added successfully!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ========================================
        // REMOVE MEDIA FROM LIST
        // ========================================

        private void removeMediaButton_Click(
            object sender, EventArgs e)
        {
            if (!(personalListsListBox.SelectedValue is int))
            {
                MessageBox.Show("Please select a list first.");
                return;
            }

            if (listMediaListView.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select media to remove.");
                return;
            }

            int listId =
                (int)personalListsListBox.SelectedValue;

            int mediaId =
                (int)listMediaListView.SelectedItems[0].Tag;

            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove this media?",
                "Remove Media",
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

                MessageBox.Show("Media removed successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ========================================
        // DELETE PERSONALIZED LIST
        // ========================================

        private void deleteListButton_Click(
            object sender, EventArgs e)
        {
            if (!(personalListsListBox.SelectedValue is int))
            {
                MessageBox.Show("Please select a list to delete.");
                return;
            }

            int listId =
                (int)personalListsListBox.SelectedValue;

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this list?",
                "Delete List",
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

                MessageBox.Show("List deleted successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ========================================
        // SHARE PERSONALIZED LIST
        // ========================================

        private void shareListButton_Click(
            object sender, EventArgs e)
        {
            if (!(personalListsListBox.SelectedValue is int))
            {
                MessageBox.Show("Please select a list first.");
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
                    MessageBox.Show(
                        "You cannot share an empty list.");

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
