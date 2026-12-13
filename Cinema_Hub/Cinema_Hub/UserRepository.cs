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

        public List<User> GetAllUsers()
        {
            return users;
        }
    }
}
