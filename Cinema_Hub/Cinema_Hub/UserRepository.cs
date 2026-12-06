using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cinema_Hub.Data;

namespace Cinema_Hub
{
    internal class UserRepository
    {
        private List<User> users;
        public UserRepository()
        {
            users = new List<User>();
        }
        public void AddUser(User user)
        {
            users.Add(user);
        }

        public void removeUser(User user)
        {
            users.Remove(user);
        }

        /*Don't think we really need an update method for this project but it could be useful in the future
        public void updateUser(User user, String newUsername, String newEmail, String newPasswordHash)
        {
            user.Username = newUsername;
            user.Email = newEmail;
            user.PasswordHash = newPasswordHash;
        }*/
        public List<User> GetAllUsers()
        {
            return users;
        }
    }
}
