using System;
using System.Collections.Generic;
using System.Text;

namespace ShipApi.Domain.Entities
{
    public enum TripType { Booking, Delivery }
    public enum TripStatus { Searching, Ongoing, Done, Cancelled }

    public class Trip
    {
        public int Id { get; set; }
        public TripType Type { get; set; }
        public TripStatus Status { get; set; } = TripStatus.Searching;
        public string Pickup { get; set; } = "";
        public string Destination { get; set; } = "";
        public double Km { get; set; }
        public List<string> RideIds { get; set; } = [];
        public decimal? Price { get; set; }   // null = tính theo đồng hồ
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int? UserId { get; set; }

        public bool Cancel()
        {
            if (Status is TripStatus.Done or TripStatus.Cancelled) return false;
            Status = TripStatus.Cancelled;
            return true;
        }
    }
}
