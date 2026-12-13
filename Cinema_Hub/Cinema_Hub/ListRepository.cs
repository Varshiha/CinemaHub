using Cinema_Hub.Data;
using Cinema_Hub.Localization;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Cinema_Hub
{
    internal class ListRepository
    {
        public void CreateList(int userId, string listName)
        {
            using (var db = new CinemaHubEntities())
            {
                RecommendationList newList = new RecommendationList();
                newList.UserId = userId;
                newList.ListName = listName;
                db.RecommendationLists.Add(newList);
                db.SaveChanges();
            }
        }

        public List<RecommendationList> GetLists(int userId)
        {
            using (var db = new CinemaHubEntities())
            {
                var lists = from list in db.RecommendationLists
                            where list.UserId == userId
                            orderby list.ListName
                            select list;
                return lists.ToList();
            }
        }

        public List<Media> GetListMedia(int userId, int listId)
        {
            using (var db = new CinemaHubEntities())
            {
                var list = db.RecommendationLists.FirstOrDefault(l => l.ListId == listId && l.UserId == userId);

                if (list == null)
                {
                    return new List<Media>();
                }

                var mediaList = from media in list.MediaItems
                                orderby media.Title
                                select media;
                return mediaList.ToList();
            }
        }

        public List<Media> GetAllMedia()
        {
            using (var db = new CinemaHubEntities())
            {
                var mediaList = from media in db.Media
                                orderby media.Title
                                select media;
                return mediaList.ToList();
            }
        }

        public void AddMediaToList(int userId, int listId, int mediaId)
        {
            using (var db = new CinemaHubEntities())
            {
                var list = db.RecommendationLists.FirstOrDefault(l => l.ListId == listId && l.UserId == userId);
                var media = db.Media.Find(mediaId);
                if (list == null || media == null){ throw new Exception(Messages.ListOrMediaNotFound); }
                if (list.MediaItems.Any(m => m.MediaId == mediaId)){throw new Exception(Messages.MediaAlreadyInList);}
                list.MediaItems.Add(media);
                db.SaveChanges();
            }
        }
        public void RemoveMediaFromList(int userId, int listId, int mediaId)
        {
            using (var db = new CinemaHubEntities())
            {
                var list = db.RecommendationLists.FirstOrDefault(l => l.ListId == listId && l.UserId == userId);
                if (list == null){throw new Exception(Messages.ListNotFound);}
                var media = list.MediaItems.FirstOrDefault(m => m.MediaId == mediaId);
                if (media == null){throw new Exception(Messages.MediaNotFoundInList);}
                list.MediaItems.Remove(media);
                db.SaveChanges();
            }
        }
        public void DeleteList(int userId, int listId)
        {
            using (var db = new CinemaHubEntities())
            {
                var list = db.RecommendationLists.FirstOrDefault(l => l.ListId == listId && l.UserId == userId);

                if (list == null){
                    throw new Exception(Messages.ListNotFound);
                }

                if (db.Recommendations.Any(r => r.ListId == listId))
                {
                    throw new Exception(Messages.CannotDeleteSharedList);
                }

                list.MediaItems.Clear();
                db.RecommendationLists.Remove(list);
                db.SaveChanges();
            }
        }
    }
}