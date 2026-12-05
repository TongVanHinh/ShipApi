using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShipApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipApi.Infrastructure.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> e)
        {
            e.HasIndex(u => u.ZaloId).IsUnique();
            e.Property(u => u.ZaloId).HasMaxLength(64);
            e.Property(u => u.Name).HasMaxLength(200);
            e.Property(u => u.AvatarUrl).HasMaxLength(1000);
        }
    }
}
