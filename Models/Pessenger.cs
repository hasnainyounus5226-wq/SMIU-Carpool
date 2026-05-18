using System;

namespace SMIUCarpool.Models
{
    public class Passenger : User
    {
        // Constructor
        public Passenger(string id, string name, string email, string phone, double rating) 
            : base(id, name, email, phone, "Passenger", rating)
        {
        }

        // Method Override
        public override string GetDashboardInfo()
        {
            return $"[Passenger Dashboard] Name: {Name} | Rating: {Rating} Stars";
        }
    }
}