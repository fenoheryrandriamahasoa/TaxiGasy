using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TaxiGasy.Api.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Phone { get; set; }

        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; } // client ou chauffeur

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Relations
        public Driver DriverProfile { get; set; }

        public ICollection<Trip> ClientTrips { get; set; }

        public ICollection<Rating> RatingsGiven { get; set; }
    }
}