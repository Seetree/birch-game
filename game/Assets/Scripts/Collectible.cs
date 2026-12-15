namespace Birch.Game
{
    using UnityEngine;

    /// <summary>
    /// A hidden item: deactivates itself the first time the tagged player
    /// enters its trigger and reports the pickup to the run controller.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class Collectible : MonoBehaviour
    {
        bool collected;
        RunController run;

        /// <summary>True once this item has been picked up.</summary>
        public bool Collected => collected;

        void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        void Start()
        {
            run = FindAnyObjectByType<RunController>();
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                Collect();
            }
        }

        /// <summary>Records the pickup. Ignored outside a live run or on repeat calls.</summary>
        public void Collect()
        {
            if (collected || run == null || !run.IsRunning)
            {
                return;
            }

            collected = true;
            run?.Tracker?.Collect();
            gameObject.SetActive(false);
        }

        /// <summary>Restores this item for a restarted run.</summary>
        public void ResetForRestart()
        {
            collected = false;
            gameObject.SetActive(true);
        }
    }
}