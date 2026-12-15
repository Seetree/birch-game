namespace Birch.Game.Tests
{
    using NUnit.Framework;

    [TestFixture]
    public class ClockFormatTests
    {
        [TestCase(60f, "1:00")]
        [TestCase(59.4f, "1:00")]
        [TestCase(45f, "0:45")]
        [TestCase(5f, "0:05")]
        [TestCase(0f, "0:00")]
        [TestCase(-3f, "0:00")]
        public void FormatClockRoundsUpToWholeMinutesSeconds(float seconds, string expected)
        {
            Assert.AreEqual(expected, RunController.FormatClock(seconds));
        }
    }
}