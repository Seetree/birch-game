namespace Birch.Game.Tests
{
    using System.Collections;
    using NUnit.Framework;
    using UnityEngine;
    using UnityEngine.TestTools;

    /// <summary>
    /// Verifies the player stays locked at the spawn point until a run
    /// starts, so the menu cannot be used to pre-position for pickups.
    /// </summary>
    public class PlayerControllerTests
    {
        [UnityTest]
        public IEnumerator MovementIsLockedUntilRunStarts()
        {
            var runGo = new GameObject("Run");
            var run = runGo.AddComponent<RunController>();
            var playerGo = new GameObject("Player");
            playerGo.tag = "Player";
            var body = playerGo.AddComponent<Rigidbody>();
            var player = playerGo.AddComponent<PlayerController>();
            yield return null;

            player.ApplyMovement(new Vector2(1f, 1f));
            yield return null;
            Assert.AreEqual(0f, body.linearVelocity.x, 0.001f, "movement must stay locked before the run starts");
            Assert.AreEqual(0f, body.linearVelocity.z, 0.001f, "movement must stay locked before the run starts");

            run.StartRun();
            yield return null;

            player.ApplyMovement(new Vector2(1f, 0f));
            yield return null;
            Assert.AreEqual(6f, body.linearVelocity.x, 0.001f, "movement should apply once the run starts");

            Object.Destroy(runGo);
            Object.Destroy(playerGo);
            yield return null;
        }
    }
}