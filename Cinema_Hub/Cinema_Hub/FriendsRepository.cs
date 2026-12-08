using Cinema_Hub.Data;
using Cinema_Hub.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinema_Hub
{
    internal class FriendsRepository
    {
        public User SearchUser(string username)
        {
            using (var db = new CinemaHubEntities())
            {
                return db.Users.FirstOrDefault(u => u.Username == username);
            }
        }

        public void AddFriend(int userId, int friendId)
        {
            using (var db = new CinemaHubEntities())
            {
                var user = db.Users.Find(userId);
                var friend = db.Users.Find(friendId);

                if (user == null || friend == null)
                {
                    throw new Exception(Messages.UserNotFound);
                }

                if (userId == friendId)
                {
                    throw new Exception(Messages.CannotAddYourself);
                }

                if (user.FriendsWithLowerId.Contains(friend) ||
                    user.FriendsWithHigherId.Contains(friend))
                {
                    throw new Exception(Messages.AlreadyFriends);
                }

                if (userId < friendId)
                {
                    user.FriendsWithHigherId.Add(friend);
                }
                else
                {
                    friend.FriendsWithHigherId.Add(user);
                }

                db.SaveChanges();
            }
        }

        public List<User> GetFriends(int userId)
        {
            using (var db = new CinemaHubEntities())
            {
                var user = db.Users.Find(userId);

                if (user == null)
                {
                    return new List<User>();
                }

                return user.FriendsWithLowerId
                    .Union(user.FriendsWithHigherId)
                    .OrderBy(u => u.Username)
                    .ToList();
            }
        }

        public void RemoveFriend(int userId, int friendId)
        {
            using (var db = new CinemaHubEntities())
            {
                var user = db.Users.Find(userId);
                var friend = db.Users.Find(friendId);

                if (user == null || friend == null)
                {
                    return;
                }

                if (userId < friendId)
                {
                    user.FriendsWithHigherId.Remove(friend);
                }
                else
                {
                    friend.FriendsWithHigherId.Remove(user);
                }

                db.SaveChanges();
            }
        }
    }
}