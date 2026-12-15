namespace Birch.Game.Tests
{
    using System.Collections;
    using NUnit.Framework;
    using UnityEngine;
    using UnityEngine.TestTools;
    using UnityEngine.UI;

    /// <summary>
    /// Per-iteration QA pass mirroring the manual checklist in QA.md: the
    /// full win flow, the timeout loss flow, and a clean end state after
    /// either outcome.
    /// </summary>
    public class QaFlowTests
    {
        [UnityTest]
        public IEnumerator FullRunReachesWinWithHudUpdates()
        {
            var runGo = new GameObject("Run");
            var run = runGo.AddComponent<RunController>();
            var counterGo = new GameObject("CounterText");
            var counter = counterGo.AddComponent<Text>();
            var timerGo = new GameObject("TimerText");
            var timer = timerGo.AddComponent<Text>();
            run.CounterText = counter;
            run.TimerText = timer;
            run.StartRun();
            var first = CreateItem("First");
            var second = CreateItem("Second");
            yield return null;

            Assert.IsTrue(run.IsRunning);

            int wins = 0;
            run.Won += () => wins++;

            first.Collect();
            Assert.AreEqual("1/2", counter.text);
            second.Collect();

            Assert.AreEqual(1, wins, "win should fire exactly once");
            Assert.IsFalse(run.IsRunning);
            Assert.AreEqual(RunController.FormatClock(run.Timer.Remaining), timer.text);

            Cleanup(runGo, counterGo, timerGo, first.gameObject, second.gameObject);
            yield return null;
        }

        [UnityTest]
        public IEnumerator TimeoutEndsRunCleanly()
        {
            var runGo = new GameObject("Run");
            var run = runGo.AddComponent<RunController>();
            yield return null;

            int wins = 0;
            int losses = 0;
            run.Won += () => wins++;
            run.Lost += () => losses++;
            run.StartRun(0.2f);
            yield return new WaitForSeconds(0.6f);

            Assert.AreEqual(1, losses);
            Assert.AreEqual(0, wins);
            Assert.IsFalse(run.IsRunning);

            yield return null;
            Assert.IsFalse(run.IsRunning);
            Assert.AreEqual(0, wins);

            Cleanup(runGo);
            yield return null;
        }

        [UnityTest]
        public IEnumerator EndStateStaysCleanAfterWin()
        {
            var runGo = new GameObject("Run");
            var run = runGo.AddComponent<RunController>();
            run.StartRun();
            var first = CreateItem("First");
            var second = CreateItem("Second");
            yield return null;

            int wins = 0;
            int losses = 0;
            run.Won += () => wins++;
            run.Lost += () => losses++;

            first.Collect();
            second.Collect();
            Assert.AreEqual(1, wins);

            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(0, losses, "an ended run must not lose after winning");
            Assert.AreEqual(1, wins);
            Assert.IsFalse(run.IsRunning);

            Cleanup(runGo, first.gameObject, second.gameObject);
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