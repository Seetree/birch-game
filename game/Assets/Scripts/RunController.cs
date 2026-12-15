namespace Birch.Game
{
    using System;
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>
    /// Owns the run clock and pickup count and drives the minimal
    /// start, play, win, lose flow for the prototype scene.
    /// </summary>
    public class RunController : MonoBehaviour
    {
        [SerializeField] float runDurationSeconds = 60f;
        [SerializeField] Text counterText;
        [SerializeField] Text resultText;

        RunTimer timer;
        PickupTracker tracker;
        bool running;

        /// <summary>The run's pickup count, available once Start has run.</summary>
        public PickupTracker Tracker => tracker;

        /// <summary>True while a run is in progress.</summary>
        public bool IsRunning => running;

        /// <summary>Fires once when every item has been collected.</summary>
        public event Action Won;

        /// <summary>Fires once when the timer expires mid-run.</summary>
        public event Action Lost;

        void Start()
        {
            int itemCount = FindObjectsByType<Collectible>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).Length;
            tracker = new PickupTracker(itemCount);
            tracker.Changed += (collected, total) =>
            {
                if (counterText != null)
                {
                    counterText.text = collected + "/" + total;
                }
            };
            tracker.Completed += Win;
            StartRun();
        }

        /// <summary>Starts a run using the serialized duration.</summary>
        public void StartRun()
        {
            StartRun(runDurationSeconds);
        }

        /// <summary>Starts a run with an explicit duration, in seconds.</summary>
        public void StartRun(float durationSeconds)
        {
            timer = new RunTimer(durationSeconds);
            timer.Expired += Lose;
            running = true;
            if (resultText != null)
            {
                resultText.text = "";
            }
        }

        void Update()
        {
            if (running)
            {
                timer.Tick(Time.deltaTime);
            }
        }

        void Win()
        {
            if (!running)
            {
                return;
            }

            running = false;
            if (resultText != null)
            {
                resultText.text = "All items collected!";
            }

            Won?.Invoke();
        }

        void Lose()
        {
            if (!running)
            {
                return;
            }

            running = false;
            if (resultText != null)
            {
                resultText.text = "Time's out!";
            }

            Lost?.Invoke();
        }
    }
}