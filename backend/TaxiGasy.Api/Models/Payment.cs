using System;

namespace TaxiGasy.Api.Models
{
    public class Payment
    {
        public int Id { get; set; }

        public int TripId { get; set; }

        public decimal Amount { get; set; }

        public string PaymentMethod { get; set; }
        // cash / mobile_money

        public string Status { get; set; }
        // pending / completed / failed

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Relations
        public Trip Trip { get; set; }
    }
}