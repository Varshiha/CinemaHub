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
    public partial class SignUpForm : Form
    {
        //Update with credentials class asap
        public SignUpForm()
        {
            InitializeComponent();
            invalidMessageLabel.Visible = false;
        }

        private void createAccountButton_Click(object sender, EventArgs e)
        {
            String username = usernameTextBox.Text;
            String email = emailTextBox.Text;
            String password = passwordTextBox.Text;
            String confirmPassword = confirmPasswordTextBox.Text;

            if (checkExistence(username, email))
            {
                invalidMessageLabel.Text = "Username or email already exists.";
                invalidMessageLabel.Visible = true;
            }
            else if(checkUsername(username) == true && checkValidPassword(password) == true && checkValidEmail(email) == true && checkValidConfirmPassword(password, confirmPassword) == true)
            {
               var db = new CinemaHubEntities();
                var newUser = new Cinema_Hub.Data.User
                {
                    Username = username,
                    Email = email,
                    PasswordHash = password
                };
                db.Users.Add(newUser);
                db.SaveChanges();
                MessageBox.Show("Account created successfully!");
                this.Close();
            }
        }

        private void logInButton_Click(object sender, EventArgs e)
        {
            //LogInForm logIn = new LogInForm();
            //logIn.Show();
            //this.Hide();
            this.Close();
        }

        public bool checkExistence(String usernameToCheck, String emailToCheck)
        {
            var db = new CinemaHubEntities();
            var users = db.Users.ToArray();
            if (users.Any(u => u.Username == usernameToCheck || u.Email == emailToCheck))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool checkUsername(String username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                invalidMessageLabel.Text = "Username cannot be empty.";
                invalidMessageLabel.Visible = true;
                return false;
            }

            if (username.Length < 5 || username.Length > 15)
            {
                invalidMessageLabel.Text = "Username must be between 5 and 15 characters long.";
                invalidMessageLabel.Visible = true;
                return false;
            }

            foreach (char c in username)
            {
                if (!char.IsLetterOrDigit(c))
                {
                    invalidMessageLabel.Text = "Username must not contain white spaces or special characters.";
                    invalidMessageLabel.Visible = true;
                    return false;
                }
            }

            return true;
        }

        public bool checkValidPassword(String password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8)
            {
                invalidMessageLabel.Text = "Password must be at least 8 characters long.";
                invalidMessageLabel.Visible = true;
                return false;
            }

            int digitCount = 0;
            int uppercaseCount = 0;
            int lowercaseCount = 0;

            foreach (char c in password)
            {
                if (char.IsWhiteSpace(c))
                {
                    invalidMessageLabel.Text = "Password must not contain white spaces.";
                    invalidMessageLabel.Visible = true;
                    return false;
                }
                if (char.IsDigit(c))
                {
                    digitCount++;
                }
                else if (char.IsUpper(c))
                {
                    uppercaseCount++;
                }
                else if (char.IsLower(c))
                {
                    lowercaseCount++;
                }
            }

            if (digitCount < 2 || uppercaseCount < 1 || lowercaseCount < 1)
            {
                invalidMessageLabel.Text = "Password must contain at least 2 digits, 1 uppercase letter, and 1 lowercase letter.";
                invalidMessageLabel.Visible = true;
                return false;
            }

            invalidMessageLabel.Visible = false;
            return true;
        }

        public bool checkValidEmail(String email)
        {
            if (email.Contains("@") && email.Contains("."))
            {
                return true;
            }
            else
            {

                invalidMessageLabel.Text = "Please enter a valid email address.";
                invalidMessageLabel.Visible = true;
                return false;
            }
        }

        public bool checkValidConfirmPassword(String password, String confirmPassword)
        {
            if (password == confirmPassword)
            {
                return true;
            }
            else
            {
                invalidMessageLabel.Text = "Passwords do not match.";
                invalidMessageLabel.Visible = true;
                return false;
            }
        }

        
    }
}
