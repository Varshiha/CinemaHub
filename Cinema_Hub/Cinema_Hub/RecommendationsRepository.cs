using Cinema_Hub.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Cinema_Hub
{
    internal class RecommendationsRepository
    {
        // GET FRIENDS OF THE LOGGED-IN USER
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
                    .Concat(user.FriendsWithHigherId)
                    .OrderBy(u => u.Username)
                    .ToList();
            }
        }

        // SEND A RECOMMENDATION
        public void SendRecommendation(
            int userId, int listId, int receiverId)
        {
            using (var db = new CinemaHubEntities())
            {
                var user = db.Users.Find(userId);

                var list = db.RecommendationLists
                    .FirstOrDefault(l =>
                        l.ListId == listId &&
                        l.UserId == userId);

                var receiver = db.Users.Find(receiverId);

                if (user == null || receiver == null)
                {
                    throw new Exception("User not found.");
                }

                if (list == null)
                {
                    throw new Exception("List not found.");
                }

                bool isFriend =
                    user.FriendsWithLowerId.Any(
                        f => f.UserId == receiverId)
                    ||
                    user.FriendsWithHigherId.Any(
                        f => f.UserId == receiverId);

                if (!isFriend)
                {
                    throw new Exception(
                        "You can only share lists with friends.");
                }

                if (!list.MediaItems.Any())
                {
                    throw new Exception(
                        "You cannot share an empty list.");
                }

                bool alreadySent = db.Recommendations.Any(
                    r => r.ListId == listId &&
                    r.ReceiverId == receiverId);

                if (alreadySent)
                {
                    throw new Exception(
                        "You already shared this list with this friend.");
                }

                Recommendation recommendation =
                    new Recommendation
                    {
                        ListId = listId,
                        ReceiverId = receiverId,
                        SentDate = DateTime.Now
                    };

                db.Recommendations.Add(recommendation);
                db.SaveChanges();
            }
        }

        // GET RECEIVED RECOMMENDATIONS
        public List<ReceivedRecommendation> GetReceivedRecommendations(
            int userId)
        {
            using (var db = new CinemaHubEntities())
            {
                var recommendations =
                    from recommendation in db.Recommendations

                    join list in db.RecommendationLists
                        on recommendation.ListId equals list.ListId

                    join sender in db.Users
                        on list.UserId equals sender.UserId

                    where recommendation.ReceiverId == userId

                    orderby recommendation.SentDate descending

                    select new ReceivedRecommendation
                    {
                        RecommendationId =
                            recommendation.RecommendationId,

                        ListId = list.ListId,

                        ListName = list.ListName,

                        SenderName = sender.Username,

                        SentDate = recommendation.SentDate
                    };

                return recommendations.ToList();
            }
        }

        // GET MEDIA INSIDE A RECEIVED RECOMMENDATION
        public List<Media> GetReceivedMedia(
            int userId, int recommendationId)
        {
            using (var db = new CinemaHubEntities())
            {
                var recommendation = db.Recommendations
                    .FirstOrDefault(r =>
                        r.RecommendationId == recommendationId &&
                        r.ReceiverId == userId);

                if (recommendation == null)
                {
                    return new List<Media>();
                }

                var list = db.RecommendationLists
                    .Find(recommendation.ListId);

                if (list == null)
                {
                    return new List<Media>();
                }

                return list.MediaItems
                    .OrderBy(m => m.Title)
                    .ToList();
            }


        }

    }

    // MODEL USED TO DISPLAY RECEIVED RECOMMENDATIONS
    internal class ReceivedRecommendation
    {
        public int RecommendationId { get; set; }

        public int ListId { get; set; }

        public string ListName { get; set; }

        public string SenderName { get; set; }

        public DateTime SentDate { get; set; }
    }
}