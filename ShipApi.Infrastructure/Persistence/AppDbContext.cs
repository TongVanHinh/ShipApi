using Microsoft.EntityFrameworkCore;
using ShipApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipApi.Infrastructure.Persistence
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Trip> Trips => Set<Trip>();
        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder builder) =>
            builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
