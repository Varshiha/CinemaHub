using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema_Hub
{
    internal class ReceivedRecommendation
    {
        public int RecommendationId { get; set; }
        public int ListId { get; set; }
        public string ListName { get; set; }
        public string SenderName { get; set; }
        public DateTime SentDate { get; set; }
    }

}
