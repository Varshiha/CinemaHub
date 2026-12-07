
using Cinema_Hub.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Cinema_Hub
{
    internal class ListRepository
    {
        // CREATE A PERSONALIZED LIST
        public void CreateList(int userId, string listName)
        {
            using (var db = new CinemaHubEntities())
            {
                RecommendationList newList = new RecommendationList
                {
                    UserId = userId,
                    ListName = listName
                };

                db.RecommendationLists.Add(newList);
                db.SaveChanges();
            }
        }

        // RETRIEVE ALL PERSONALIZED LISTS
        public List<RecommendationList> GetLists(int userId)
        {
            using (var db = new CinemaHubEntities())
            {
                return db.RecommendationLists
                    .Where(l => l.UserId == userId)
                    .OrderBy(l => l.ListName)
                    .ToList();
            }
        }

        // RETRIEVE MEDIA INSIDE A LIST
        public List<Media> GetListMedia(int userId, int listId)
        {
            using (var db = new CinemaHubEntities())
            {
                var list = db.RecommendationLists.FirstOrDefault(
                    l => l.ListId == listId && l.UserId == userId);

                if (list == null)
                {
                    return new List<Media>();
                }

                return list.MediaItems
                    .OrderBy(m => m.Title)
                    .ToList();
            }
        }

        // RETRIEVE ALL AVAILABLE MEDIA
        public List<Media> GetAllMedia()
        {
            using (var db = new CinemaHubEntities())
            {
                return db.Media
                    .OrderBy(m => m.Title)
                    .ToList();
            }
        }

        // ADD MEDIA TO A PERSONALIZED LIST
        public void AddMediaToList(int userId, int listId, int mediaId)
        {
            using (var db = new CinemaHubEntities())
            {
                var list = db.RecommendationLists.FirstOrDefault(
                    l => l.ListId == listId && l.UserId == userId);

                var media = db.Media.Find(mediaId);

                if (list == null || media == null)
                {
                    throw new Exception("List or media not found.");
                }

                if (list.MediaItems.Any(m => m.MediaId == mediaId))
                {
                    throw new Exception(
                        "This media is already in your list.");
                }

                list.MediaItems.Add(media);

                db.SaveChanges();
            }
        }

        // REMOVE MEDIA FROM A PERSONALIZED LIST
        public void RemoveMediaFromList(
            int userId, int listId, int mediaId)
        {
            using (var db = new CinemaHubEntities())
            {
                var list = db.RecommendationLists.FirstOrDefault(
                    l => l.ListId == listId && l.UserId == userId);

                if (list == null)
                {
                    throw new Exception("List not found.");
                }

                var media = list.MediaItems.FirstOrDefault(
                    m => m.MediaId == mediaId);

                if (media == null)
                {
                    throw new Exception("Media not found in this list.");
                }

                list.MediaItems.Remove(media);

                db.SaveChanges();
            }
        }

        // DELETE A PERSONALIZED LIST
        public void DeleteList(int userId, int listId)
        {
            using (var db = new CinemaHubEntities())
            {
                var list = db.RecommendationLists.FirstOrDefault(
                    l => l.ListId == listId && l.UserId == userId);

                if (list == null)
                {
                    throw new Exception("List not found.");
                }

                // Protect recommendations already sent to friends
                if (db.Recommendations.Any(r => r.ListId == listId))
                {
                    throw new Exception(
                        "This list cannot be deleted because it has " +
                        "been shared with friends.");
                }

                // Remove relationships with media
                list.MediaItems.Clear();

                // Delete the personalized list
                db.RecommendationLists.Remove(list);

                db.SaveChanges();
            }
        }
    }
}
