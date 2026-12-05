using System;

namespace Zoo.Inventory
{
    public static class Program
    {
        public static void Main()
        {
            var store = new FeedStore();
            store.Add("hay", 500);
            store.Add("fish", 40);

            // Legacy habit: blocking on async.
            var hayDays = store.DaysLeftAsync("hay", 25).Result;
            Console.WriteLine("hay: " + hayDays.ToString("F1") + " days");
            Console.WriteLine("fish: " + store.DaysLeft("fish", 4).ToString("F1") + " days");
        }
    }
}
