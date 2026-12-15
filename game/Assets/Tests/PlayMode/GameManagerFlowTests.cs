namespace Birch.Game.Tests
{
    using System.Collections;
    using NUnit.Framework;
    using UnityEngine;
    using UnityEngine.TestTools;

    /// <summary>
    /// Flow tests for the GameManager state machine: menu start, pause freeze,
    /// and the ending restart cycle, mirroring the manual checklist.
    /// </summary>
    public class GameManagerFlowTests
    {
        [UnityTest]
        public IEnumerator MenuStartsRunAndEndingRestartsIt()
        {
            var rig = BuildRig();
            yield return null;

            Assert.AreEqual(GameState.Menu, rig.Manager.State);
            Assert.IsTrue(rig.Manager.MenuPanel.activeSelf);
            Assert.IsFalse(rig.Manager.PausePanel.activeSelf);
            Assert.IsFalse(rig.Manager.EndPanel.activeSelf);
            Assert.IsFalse(rig.Run.IsRunning);

            rig.Manager.StartGame();
            yield return null;

            Assert.AreEqual(GameState.Playing, rig.Manager.State);
            Assert.IsFalse(rig.Manager.MenuPanel.activeSelf);
            Assert.IsTrue(rig.Run.IsRunning);

            foreach (var item in rig.Items)
            {
                item.Collect();
            }

            yield return null;

            Assert.AreEqual(GameState.Won, rig.Manager.State);
            Assert.IsTrue(rig.Manager.EndPanel.activeSelf);

            rig.Manager.RestartGame();
            yield return null;

            Assert.AreEqual(GameState.Playing, rig.Manager.State);
            Assert.IsTrue(rig.Run.IsRunning);
            foreach (var item in rig.Items)
            {
                Assert.IsFalse(item.Collected);
                Assert.IsTrue(item.gameObject.activeSelf);
            }

            Time.timeScale = 1f;
            rig.Cleanup();
            yield return null;
        }

        [UnityTest]
        public IEnumerator MenuIgnoresCollections()
        {
            var rig = BuildRig();
            yield return null;

            rig.Items[0].Collect();
            yield return null;

            Assert.IsFalse(rig.Items[0].Collected, "menu items must not be collectible");
            Assert.IsTrue(rig.Items[0].gameObject.activeSelf, "menu items must stay in the scene");
            Assert.AreEqual(GameState.Menu, rig.Manager.State, "menu collections must not end the run");

            rig.Cleanup();
            yield return null;
        }

        [UnityTest]
        public IEnumerator PauseFreezesTimeAndResumeRestoresIt()
        {
            var rig = BuildRig();
            yield return null;

            rig.Manager.StartGame();
            rig.Manager.TogglePause();
            yield return null;

            Assert.AreEqual(GameState.Paused, rig.Manager.State);
            Assert.AreEqual(0f, Time.timeScale);
            Assert.IsTrue(rig.Manager.PausePanel.activeSelf);

            rig.Manager.TogglePause();
            yield return null;

            Assert.AreEqual(GameState.Playing, rig.Manager.State);
            Assert.AreEqual(1f, Time.timeScale);
            Assert.IsFalse(rig.Manager.PausePanel.activeSelf);

            Time.timeScale = 1f;
            rig.Cleanup();
            yield return null;
        }

        [UnityTest]
        public IEnumerator StartGameScattersItemsToNewPositions()
        {
            var rig = BuildRig();
            yield return null;

            var before = new Vector3[rig.Items.Length];
            for (int i = 0; i < before.Length; i++)
            {
                before[i] = rig.Items[i].transform.position;
            }

            rig.Manager.StartGame();
            yield return null;

            int moved = 0;
            for (int i = 0; i < rig.Items.Length; i++)
            {
                Vector3 after = rig.Items[i].transform.position;
                if (Vector3.Distance(before[i], after) > 0.01f)
                {
                    moved++;
                }

                Assert.LessOrEqual(Mathf.Abs(after.x), 14f, "scatter must stay inside the walls");
                Assert.LessOrEqual(Mathf.Abs(after.z), 14f, "scatter must stay inside the walls");
            }

            Assert.Greater(moved, 0, "starting a run should scatter the items");

            Time.timeScale = 1f;
            rig.Cleanup();
            yield return null;
        }

        static Rig BuildRig()
        {
            var runGo = new GameObject("Run");
            var run = runGo.AddComponent<RunController>();
            var items = new Collectible[2];
            for (int i = 0; i < items.Length; i++)
            {
                var go = new GameObject("Item " + i);
                go.AddComponent<BoxCollider>();
                items[i] = go.AddComponent<Collectible>();
            }

            var managerGo = new GameObject("GameManager");
            var manager = managerGo.AddComponent<GameManager>();
            var placerGo = new GameObject("ItemPlacer");
            manager.Placer = placerGo.AddComponent<ItemPlacer>();
            var menu = CreatePanel("MenuPanel", true);
            var pause = CreatePanel("PausePanel", false);
            var end = CreatePanel("EndPanel", false);
            manager.MenuPanel = menu;
            manager.PausePanel = pause;
            manager.EndPanel = end;

            return new Rig(managerGo, manager, runGo, run, items, menu, pause, end, placerGo);
        }

        static GameObject CreatePanel(string name, bool active)
        {
            var go = new GameObject(name);
            go.SetActive(active);
            return go;
        }

        sealed class Rig
        {
            public Rig(GameObject managerGo, GameManager manager, GameObject runGo, RunController run, Collectible[] items, GameObject menu, GameObject pause, GameObject end, GameObject placerGo)
            {
                ManagerGo = managerGo;
                Manager = manager;
                RunGo = runGo;
                Run = run;
                Items = items;
                Menu = menu;
                Pause = pause;
                End = end;
                PlacerGo = placerGo;
            }

            public GameObject ManagerGo { get; }
            public GameManager Manager { get; }
            public GameObject RunGo { get; }
            public RunController Run { get; }
            public Collectible[] Items { get; }
            public GameObject Menu { get; }
            public GameObject Pause { get; }
            public GameObject End { get; }
            public GameObject PlacerGo { get; }

            public void Cleanup()
            {
                Object.Destroy(ManagerGo);
                Object.Destroy(RunGo);
                Object.Destroy(Menu);
                Object.Destroy(Pause);
                Object.Destroy(End);
                Object.Destroy(PlacerGo);
                foreach (var item in Items)
                {
                    if (item != null)
                    {
                        Object.Destroy(item.gameObject);
                    }
                }
            }
        }
    }
}