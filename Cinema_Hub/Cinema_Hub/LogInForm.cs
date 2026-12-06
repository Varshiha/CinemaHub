using Cinema_Hub.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinema_Hub
{
    public partial class LogInForm : Form
    {
        public LogInForm()
        {
            InitializeComponent();
            invalidMessageLabel.Visible = false;
        }

        private void createAccountButton_Click(object sender, EventArgs e)
        {
            SignUpForm signUpForm = new SignUpForm();
            signUpForm.Show();
            this.Hide();
        }

        private void signInButton_Click(object sender, EventArgs e)
        {
            String username = usernameTextBox.Text;
            String password = passwordTextBox.Text;

            if (checkExistence(username, password) == false)
            {
                invalidMessageLabel.Visible = true;
                invalidMessageLabel.Text = "Invalid username or password.";
            }
            else
            {
                invalidMessageLabel.Visible = false;
                this.Hide();
                using(MainBrowseForm mainBrowseForm = new MainBrowseForm())
                {
                    mainBrowseForm.ShowDialog();
                }
                this.Show();
            }
        }

        public bool checkExistence(String usernameToCheck, String passwordToCheck)
        {
           var db = new CinemaHubEntities();
            var users = db.Users.ToArray();
            if(users.Any(u => u.Username == usernameToCheck && u.PasswordHash == passwordToCheck))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
