using ShipApi.Domain.Entities;
using ShipApi.Domain.Pricing;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipApi.Application.Trips
{
    public class TripService(ITripRepository repository)
    {
        public async Task<List<TripDto>> ListAsync(int userId, TripStatus? status, CancellationToken ct) =>
            (await repository.ListAsync(userId, status, ct)).Select(TripDto.From).ToList();

        public async Task<TripDto?> GetAsync(int id, int userId, CancellationToken ct)
        {
            var trip = await repository.FindAsync(id, userId, ct);
            return trip is null ? null : TripDto.From(trip);
        }

        public async Task<(TripDto? Trip, Dictionary<string, string[]> Errors)> CreateAsync(
            int userId, CreateTripRequest r, CancellationToken ct)
        {
            var errors = Validate(r);
            if (errors.Count > 0) return (null, errors);

            var rideIds = r.RideIds!.Distinct().ToList();
            var trip = new Trip
            {
                UserId = userId,
                Type = r.Type,
                Pickup = r.Pickup!.Trim(),
                Destination = r.Destination!.Trim(),
                Km = r.Km,
                RideIds = rideIds,
                Price = PriceCalculator.Estimate(rideIds, r.Km)
            };
            repository.Add(trip);
            await repository.SaveAsync(ct);
            return (TripDto.From(trip), errors);
        }

        public async Task<CancelResult> CancelAsync(int id, int userId, CancellationToken ct)
        {
            var trip = await repository.FindAsync(id, userId, ct);
            if (trip is null) return CancelResult.NotFound;
            if (!trip.Cancel()) return CancelResult.NotAllowed;
            await repository.SaveAsync(ct);
            return CancelResult.Ok;
        }

        private static Dictionary<string, string[]> Validate(CreateTripRequest r)
        {
            var errors = new Dictionary<string, string[]>();
            void Check(bool ok, string field, string message)
            {
                if (!ok) errors[field] = [message];
            }
            bool Text(string? s) => !string.IsNullOrWhiteSpace(s) && s.Length <= 300;

            Check(Enum.IsDefined(r.Type), "type", "Loại chuyến không hợp lệ");
            Check(Text(r.Pickup), "pickup", "Điểm đón bắt buộc, tối đa 300 ký tự");
            Check(Text(r.Destination), "destination", "Điểm đến bắt buộc, tối đa 300 ký tự");
            Check(r.Km > 0 && r.Km <= 500, "km", "Quãng đường phải từ trên 0 đến 500 km");
            Check(r.RideIds is { Count: > 0 } && r.RideIds.All(id => id != null && PriceCalculator.IsKnown(id)),
                "rideIds", "Chọn ít nhất một loại xe hợp lệ");
            return errors;
        }
    }
}
