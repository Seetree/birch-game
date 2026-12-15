namespace Birch.Game.Tests
{
    using NUnit.Framework;

    [TestFixture]
    public class RunTimerTests
    {
        [Test]
        public void TickReducesRemaining()
        {
            var timer = new RunTimer(10f);
            timer.Tick(4f);
            Assert.AreEqual(6f, timer.Remaining);
            Assert.IsFalse(timer.IsExpired);
        }

        [Test]
        public void TickToZeroExpiresOnce()
        {
            var timer = new RunTimer(5f);
            int fired = 0;
            timer.Expired += () => fired++;

            timer.Tick(5f);

            Assert.AreEqual(0f, timer.Remaining);
            Assert.IsTrue(timer.IsExpired);
            Assert.AreEqual(1, fired);

            timer.Tick(1f);
            Assert.AreEqual(1, fired);
        }

        [Test]
        public void OvershootClampsRemainingToZero()
        {
            var timer = new RunTimer(2f);
            timer.Tick(10f);
            Assert.AreEqual(0f, timer.Remaining);
        }

        [Test]
        public void NonPositiveDeltaIsIgnored()
        {
            var timer = new RunTimer(5f);
            timer.Tick(0f);
            timer.Tick(-2f);
            Assert.AreEqual(5f, timer.Remaining);
        }

        [Test]
        public void ZeroDurationStartsExpired()
        {
            var timer = new RunTimer(0f);
            Assert.IsTrue(timer.IsExpired);
        }
    }
}