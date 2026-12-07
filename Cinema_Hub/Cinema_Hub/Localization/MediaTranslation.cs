using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema_Hub.Localization
{
    internal class MediaTranslation
    {
        public static string TranslateGenre(string genre)
        {
            switch (genre)
            {
                case "Comedy":
                    return Messages.Comedy;

                case "Action":
                    return Messages.Action;

                case "Thriller":
                    return Messages.Thriller;

                case "Science-Fiction":
                    return Messages.ScienceFiction;

                case "Romance":
                    return Messages.Romance;

                case "Crime":
                    return Messages.Crime;

                default:
                    return genre;
            }
        }

        public static string TranslateMediaType(string mediaType)
        {
            switch (mediaType)
            {
                case "Movie":
                    return Messages.Movie;

                case "Series":
                    return Messages.Series;

                default:
                    return mediaType;
            }
        }
    }
}
