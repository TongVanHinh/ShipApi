using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShipApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipApi.Infrastructure.Configurations
{
    public class TripConfiguration : IEntityTypeConfiguration<Trip>
    {
        public void Configure(EntityTypeBuilder<Trip> e)
        {
            e.Property(t => t.Type).HasConversion<string>().HasMaxLength(20);
            e.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(t => t.Pickup).HasMaxLength(300);
            e.Property(t => t.Destination).HasMaxLength(300);
            e.Property(t => t.Price).HasPrecision(12, 0);
            e.HasOne<User>().WithMany().HasForeignKey(t => t.UserId);
        }
    }
}
