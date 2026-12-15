namespace Birch.Game.Tests
{
    using System.Collections;
    using NUnit.Framework;
    using UnityEngine;
    using UnityEngine.TestTools;
    using UnityEngine.UI;

    public class RunFlowTests
    {
        [UnityTest]
        public IEnumerator CollectingEveryItemWinsTheRun()
        {
            var runGo = new GameObject("Run");
            var run = runGo.AddComponent<RunController>();
            var first = CreateItem("First");
            var second = CreateItem("Second");
            run.StartRun();
            yield return null;

            bool won = false;
            run.Won += () => won = true;

            first.Collect();
            second.Collect();

            Assert.IsTrue(won);
            Assert.IsFalse(run.IsRunning);
            Assert.AreEqual(2, run.Tracker.Collected);

            Cleanup(runGo, first.gameObject, second.gameObject);
            yield return null;
        }

        [UnityTest]
        public IEnumerator TimerExpiryLosesTheRun()
        {
            var runGo = new GameObject("Run");
            var run = runGo.AddComponent<RunController>();
            yield return null;

            bool lost = false;
            run.Lost += () => lost = true;
            run.StartRun(0.2f);
            yield return new WaitForSeconds(0.6f);

            Assert.IsTrue(lost);
            Assert.IsFalse(run.IsRunning);

            Cleanup(runGo);
            yield return null;
        }

        [UnityTest]
        public IEnumerator DoubleCollectCountsOnce()
        {
            var runGo = new GameObject("Run");
            var run = runGo.AddComponent<RunController>();
            var item = CreateItem("Item");
            run.StartRun();
            yield return null;

            item.Collect();
            item.Collect();

            Assert.AreEqual(1, run.Tracker.Collected);
            Assert.IsTrue(run.Tracker.AllCollected);

            Cleanup(runGo, item.gameObject);
            yield return null;
        }

        [UnityTest]
        public IEnumerator CountdownTextTracksTheClock()
        {
            var runGo = new GameObject("Run");
            var run = runGo.AddComponent<RunController>();
            var textGo = new GameObject("TimerText");
            var label = textGo.AddComponent<Text>();
            run.TimerText = label;
            yield return null;

            run.StartRun(5f);
            yield return new WaitForSeconds(1.1f);

            Assert.Less(run.Timer.Remaining, 5f);
            Assert.AreEqual(RunController.FormatClock(run.Timer.Remaining), label.text);

            Cleanup(runGo, textGo);
            yield return null;
        }

        static Collectible CreateItem(string name)
        {
            var go = new GameObject(name);
            go.AddComponent<BoxCollider>();
            return go.AddComponent<Collectible>();
        }

        static void Cleanup(params GameObject[] gameObjects)
        {
            foreach (var go in gameObjects)
            {
                if (go != null)
                {
                    Object.Destroy(go);
                }
            }
        }
    }
}