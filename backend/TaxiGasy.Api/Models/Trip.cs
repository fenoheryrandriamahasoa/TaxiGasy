using System;
using System.Collections.Generic;

namespace TaxiGasy.Api.Models
{
    public class Trip
    {
        public int Id { get; set; }

        public int ClientId { get; set; }

        public int DriverId { get; set; }

        public double StartLatitude { get; set; }

        public double StartLongitude { get; set; }

        public double DestinationLatitude { get; set; }

        public double DestinationLongitude { get; set; }

        public decimal Price { get; set; }

        public string Status { get; set; }
        // requested / accepted / started / completed / cancelled

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Relations
        public User Client { get; set; }

        public Driver Driver { get; set; }

        public Payment Payment { get; set; }

        public Rating Rating { get; set; }
    }
}