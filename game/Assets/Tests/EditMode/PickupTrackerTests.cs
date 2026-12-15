namespace Birch.Game.Tests
{
    using NUnit.Framework;

    [TestFixture]
    public class PickupTrackerTests
    {
        [Test]
        public void CollectIncrementsAndReportsCounts()
        {
            var tracker = new PickupTracker(3);
            int lastCollected = -1;
            int lastTotal = -1;
            tracker.Changed += (collected, total) =>
            {
                lastCollected = collected;
                lastTotal = total;
            };

            tracker.Collect();

            Assert.AreEqual(1, tracker.Collected);
            Assert.AreEqual(1, lastCollected);
            Assert.AreEqual(3, lastTotal);
        }

        [Test]
        public void CompletesOnLastCollect()
        {
            var tracker = new PickupTracker(2);
            bool completed = false;
            tracker.Completed += () => completed = true;

            tracker.Collect();
            Assert.IsFalse(completed);

            tracker.Collect();
            Assert.IsTrue(tracker.AllCollected);
            Assert.IsTrue(completed);
        }

        [Test]
        public void CollectBeyondTotalIsIgnored()
        {
            var tracker = new PickupTracker(1);
            tracker.Collect();
            tracker.Collect();
            Assert.AreEqual(1, tracker.Collected);
        }

        [Test]
        public void EmptyRunNeverCompletes()
        {
            var tracker = new PickupTracker(0);
            tracker.Collect();
            Assert.IsFalse(tracker.AllCollected);
            Assert.AreEqual(0, tracker.Collected);
        }
    }
}