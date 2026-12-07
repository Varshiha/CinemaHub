using Cinema_Hub.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Cinema_Hub
{
    internal class Credentials
    {

        public static bool checkExistence(String usernameToCheck, String emailToCheck)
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

        public static bool checkUsername(String username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return false;
            }

            if (username.Length < 5 || username.Length > 15)
            {
                
                return false;
            }

            foreach (char c in username)
            {
                if (!char.IsLetterOrDigit(c))
                {
                    return false;
                }
            }

            return true;
        }

        public static bool checkValidPassword(String password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8)
            {
                
                return false;
            }

            int digitCount = 0;
            int uppercaseCount = 0;
            int lowercaseCount = 0;

            foreach (char c in password)
            {
                if (char.IsWhiteSpace(c))
                {
                    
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
                
                return false;
            }

            
            return true;
        }

        public static bool checkValidEmail(String email)
        {
            if (email.Contains("@") && email.Contains("."))
            {
                return true;
            }
            else
            {

               
                return false;
            }
        }

        public static bool checkValidConfirmPassword(String password, String confirmPassword)
        {
            if (password == confirmPassword)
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
