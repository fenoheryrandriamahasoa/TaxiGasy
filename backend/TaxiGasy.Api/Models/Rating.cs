namespace TaxiGasy.Api.Models
{
    public class Rating
    {
        public int Id { get; set; }

        public int TripId { get; set; }

        public int ClientId { get; set; }

        public int DriverId { get; set; }

        public int Score { get; set; }

        public string Comment { get; set; }

        // Relations
        public Trip Trip { get; set; }

        public User Client { get; set; }

        public Driver Driver { get; set; }
    }
}