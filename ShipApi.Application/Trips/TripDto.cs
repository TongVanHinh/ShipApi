using System;
using System.Collections.Generic;
using System.Text;
using ShipApi.Domain.Entities;

namespace ShipApi.Application.Trips
{
    public record TripDto(int Id, TripType Type, TripStatus Status, string Pickup, string Destination,
    double Km, List<string> RideIds, decimal? Price, DateTime CreatedAt)
    {
        public static TripDto From(Trip t) => new(t.Id, t.Type, t.Status, t.Pickup, t.Destination,
            t.Km, t.RideIds, t.Price, t.CreatedAt);
    }

    public record CreateTripRequest(TripType Type, string? Pickup, string? Destination,
        double Km, List<string>? RideIds);

    public enum CancelResult { Ok, NotFound, NotAllowed }

}
