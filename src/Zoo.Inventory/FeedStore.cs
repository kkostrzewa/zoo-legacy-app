using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo.Inventory
{
    public class FeedStore
    {
        private readonly Dictionary<string, double> stockKg = new Dictionary<string, double>();

        public void Add(string feed, double kg)
        {
            if (stockKg.ContainsKey(feed)) stockKg[feed] += kg;
            else stockKg[feed] = kg;
        }

        public double DaysLeft(string feed, double kgPerDay)
        {
            if (kgPerDay <= 0) return double.PositiveInfinity;
            return stockKg.TryGetValue(feed, out var kg) ? kg / kgPerDay : 0;
        }

        public Task<double> DaysLeftAsync(string feed, double kgPerDay) =>
            Task.FromResult(DaysLeft(feed, kgPerDay));
    }
}
