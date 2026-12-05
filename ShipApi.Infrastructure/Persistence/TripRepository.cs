using Microsoft.EntityFrameworkCore;
using ShipApi.Application.Trips;
using ShipApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipApi.Infrastructure.Persistence
{
    public class TripRepository(AppDbContext db) : ITripRepository
    {
        public Task<List<Trip>> ListAsync(int userId, TripStatus? status, CancellationToken ct) =>
            db.Trips.AsNoTracking()
            .Where(t => t.UserId == userId && (status == null || t.Status == status))
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(ct);

        public Task<Trip?> FindAsync(int id, int userId, CancellationToken ct) =>
            db.Trips.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId, ct);

        public void Add(Trip trip) => db.Trips.Add(trip);

        public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
    }
}
