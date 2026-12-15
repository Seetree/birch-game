namespace Birch.Game.Tests
{
    using System.Collections.Generic;
    using NUnit.Framework;
    using UnityEngine;

    [TestFixture]
    public class ItemPlacerTests
    {
        [Test]
        public void ScatterKeepsItemsInsideBoundsSpawnClearAndSpaced()
        {
            var placerGo = new GameObject("Placer");
            var placer = placerGo.AddComponent<ItemPlacer>();
            var items = new Collectible[6];
            for (int i = 0; i < items.Length; i++)
            {
                var go = new GameObject("Item " + i);
                go.AddComponent<BoxCollider>();
                items[i] = go.AddComponent<Collectible>();
            }

            placer.RandomizePlacement(new System.Random(1234));

            var taken = new List<Vector3>();
            foreach (var item in items)
            {
                Vector3 position = item.transform.position;
                Assert.LessOrEqual(Mathf.Abs(position.x), 14f, "x must stay inside the walls");
                Assert.LessOrEqual(Mathf.Abs(position.z), 14f, "z must stay inside the walls");
                Assert.GreaterOrEqual(
                    new Vector2(position.x, position.z).magnitude,
                    3f,
                    "items must keep clear of the spawn point");
                foreach (var other in taken)
                {
                    Assert.GreaterOrEqual(
                        Vector3.Distance(position, other),
                        2f,
                        "items must keep minimum spacing");
                }

                taken.Add(position);
            }

            Cleanup(placerGo, items);
        }

        [Test]
        public void ScatterMovesItemsOffTheStartupRing()
        {
            var placerGo = new GameObject("Placer");
            var placer = placerGo.AddComponent<ItemPlacer>();
            var items = new Collectible[4];
            for (int i = 0; i < items.Length; i++)
            {
                float angle = i * 2f * Mathf.PI / items.Length;
                var go = new GameObject("Item " + i);
                go.AddComponent<BoxCollider>();
                items[i] = go.AddComponent<Collectible>();
                items[i].transform.position = new Vector3(Mathf.Cos(angle) * 8f, 0.3f, Mathf.Sin(angle) * 8f);
            }

            placer.RandomizePlacement(new System.Random(4321));

            int moved = 0;
            foreach (var item in items)
            {
                Vector3 position = item.transform.position;
                float radius = new Vector2(position.x, position.z).magnitude;
                if (Mathf.Abs(radius - 8f) > 0.5f)
                {
                    moved++;
                }
            }

            Assert.Greater(moved, 0, "at least one item should leave the startup ring");

            Cleanup(placerGo, items);
        }

        static void Cleanup(GameObject placerGo, Collectible[] items)
        {
            Object.DestroyImmediate(placerGo);
            foreach (var item in items)
            {
                if (item != null)
                {
                    Object.DestroyImmediate(item.gameObject);
                }
            }
        }
    }
}