using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Zoo.Inventory.Tests
{
    [TestClass]
    public class FeedStoreTests
    {
        [TestMethod]
        public void DaysLeftDividesStockByDailyUse()
        {
            var store = new FeedStore();
            store.Add("hay", 500);
            Assert.AreEqual(20.0, store.DaysLeft("hay", 25), 1e-9);
        }

        [TestMethod]
        public void UnknownFeedHasNoDaysLeft()
        {
            Assert.AreEqual(0.0, new FeedStore().DaysLeft("krill", 1));
        }
    }
}
