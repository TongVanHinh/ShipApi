using System;
using System.Collections.Generic;
using System.Text;

namespace ShipApi.Domain.Pricing
{
    public static class PriceCalculator
    {
        private record Rate(decimal Base, decimal PerKm);
        private const decimal Discount = 5000;

        // Giá mẫu, bạn thay bằng bảng giá thật
        private static readonly Dictionary<string, Rate?> Rates = new()
        {
            ["vip"] = new(12000, 9000),
            ["deal4"] = new(15000, 10000),
            ["deal7"] = new(20000, 12000),
            ["special"] = new(12000, 9000),
            ["taxi"] = null
        };

        public static bool IsKnown(string id) => Rates.ContainsKey(id);

        // Khách chọn nhiều loại xe: báo giá cao nhất
        public static decimal? Estimate(IEnumerable<string> ids, double km)
        {
            var prices = ids.Select(id => Rates[id]).OfType<Rate>()
                .Select(r => Math.Round((r.Base + r.PerKm * (decimal)km) / 1000) * 1000)
                .ToList();
            return prices.Count == 0 ? null : Math.Max(prices.Max() - Discount, 0);
        }
    }
}
