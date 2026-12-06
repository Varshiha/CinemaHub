using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema_Hub
{
    internal class User
    {
        private String username;
        private String email;
        private String passwordHash;

        public User(String username, String email, String passwordHash)
        {
            Username = username;
            Email = email;
            PasswordHash = passwordHash;
        }
        public String Username
        {
            get { return username; }
            set { username = value; }
        }

        public String Email
        {
            get { return email; }
            set { email = value; }
        }

        public String PasswordHash
        {
            get { return passwordHash; }
            set { passwordHash = value; }
        }
    }
}
