using System;

namespace SMIUCarpool.Models
{
    public class Rating
    {
        public string RatingID { get; set; }
        public string RideID { get; set; }
        public string RaterID { get; set; }
        public string RatedUserID { get; set; }
        public int Stars { get; set; }
        public string Comment { get; set; }
        public string CreatedAt { get; set; }

        public Rating()
        {
            RatingID = Guid.NewGuid().ToString();
            CreatedAt = DateTime.Now.ToString();
        }
    }
}