using NUnit.Framework;
using UnityEngine;

namespace Birch.Game.Tests
{
    [TestFixture]
    public class CameraControllerTests
    {
        [Test]
        public void ClampDistanceKeepsValuesInsideBounds()
        {
            Assert.AreEqual(10f, CameraController.ClampDistance(4f, 10f, 60f));
            Assert.AreEqual(60f, CameraController.ClampDistance(90f, 10f, 60f));
            Assert.AreEqual(34f, CameraController.ClampDistance(34f, 10f, 60f));
        }

        [Test]
        public void OffsetForSitsAboveAndBehindTheTarget()
        {
            Vector3 offset = CameraController.OffsetFor(55f, 34f);

            Assert.AreEqual(34f, offset.magnitude, 0.001f);
            Assert.Greater(offset.y, 0f, "camera should sit above the target for a top-down view");
            Assert.AreEqual(0f, offset.x, 0.001f);
            Assert.Less(offset.z, 0f, "camera should sit behind the target on the horizontal axis");
        }

        [Test]
        public void OffsetForScalesWithDistance()
        {
            Assert.AreEqual(
                CameraController.OffsetFor(55f, 12f).magnitude * 2f,
                CameraController.OffsetFor(55f, 24f).magnitude,
                0.001f);
        }
    }
}