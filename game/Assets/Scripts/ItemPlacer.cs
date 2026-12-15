namespace Birch.Game
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>
    /// Scatters collectibles to random spots inside the arena on every run
    /// start. Points keep a clear zone around the player spawn and a minimum
    /// spacing from each other; the item's own height is preserved.
    /// </summary>
    public class ItemPlacer : MonoBehaviour
    {
        [SerializeField] float halfExtent = 14f;
        [SerializeField] float minSpacing = 2f;
        [SerializeField] float spawnClearRadius = 3f;
        [SerializeField] int maxAttempts = 40;

        System.Random random = new System.Random();

        /// <summary>Scatters every collectible in the scene to a fresh random spot.</summary>
        public void RandomizePlacement()
        {
            RandomizePlacement(random);
        }

        /// <summary>Same scatter with an explicit generator, so tests can seed it.</summary>
        public void RandomizePlacement(System.Random random)
        {
            var items = FindObjectsByType<Collectible>(FindObjectsInactive.Include);
            var taken = new List<Vector3>();
            foreach (var item in items)
            {
                var position = SamplePoint(taken, random, item.transform.position.y);
                item.transform.position = position;
                taken.Add(position);
            }
        }

        Vector3 SamplePoint(List<Vector3> taken, System.Random random, float height)
        {
            Vector3 candidate = Vector3.zero;
            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                float x = (float)(random.NextDouble() * 2.0 - 1.0) * halfExtent;
                float z = (float)(random.NextDouble() * 2.0 - 1.0) * halfExtent;
                candidate = new Vector3(x, height, z);

                if (new Vector2(x, z).sqrMagnitude < spawnClearRadius * spawnClearRadius)
                {
                    continue;
                }

                bool spaced = true;
                foreach (var point in taken)
                {
                    if ((candidate - point).sqrMagnitude < minSpacing * minSpacing)
                    {
                        spaced = false;
                        break;
                    }
                }

                if (spaced)
                {
                    return candidate;
                }
            }

            return candidate;
        }
    }
}