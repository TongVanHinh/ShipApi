using System;
using System.Collections.Generic;
using System.Text;
using ShipApi.Domain.Entities;

namespace ShipApi.Application.Trips
{
    public interface ITripRepository
    {
        Task<List<Trip>> ListAsync(int userId, TripStatus? status, CancellationToken ct);
        Task<Trip?> FindAsync(int id, int userId, CancellationToken ct);
        void Add(Trip trip);
        Task SaveAsync(CancellationToken ct);
    }
}
