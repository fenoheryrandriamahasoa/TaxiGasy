using System.Collections.Generic;

namespace TaxiGasy.Api.Models
{
    public class Driver
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string VehicleType { get; set; }

        public string VehicleNumber { get; set; }

        public string LicenseNumber { get; set; }

        public string Status { get; set; } // available / busy / offline

        public double Rating { get; set; }

        public decimal WalletBalance { get; set; }

        // Relations
        public User User { get; set; }

        public DriverLocation Location { get; set; }

        public ICollection<Trip> Trips { get; set; }

        public ICollection<Rating> RatingsReceived { get; set; }
    }
}