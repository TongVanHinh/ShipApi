using System;
using System.Collections.Generic;
using System.Text;

namespace ShipApi.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string ZaloId { get; set; } = "";
        public string Name { get; set; } = "";
        public string? AvatarUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
