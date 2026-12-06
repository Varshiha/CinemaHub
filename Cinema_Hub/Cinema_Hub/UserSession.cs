using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema_Hub
{
    internal class UserSession
    {
        public static int UserId { get; set; }
        public static string Username { get; set; }

        public static void Login(int userId, string username)
        {
            UserId = userId;
            Username = username;
        }

        public static void Logout()
        {
            UserId = 0;
            Username = null;
        }
    }
}
