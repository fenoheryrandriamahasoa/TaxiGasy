using System;
using NetTopologySuite.Geometries;

namespace TaxiGasy.Api.Models
{
    public class DriverLocation
    {
        public int Id { get; set; }

        public int DriverId { get; set; }

        public Point Location { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public Driver Driver { get; set; }
    }
}