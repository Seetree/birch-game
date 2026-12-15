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
        [SerializeField] Text timerText;

        RunTimer timer;
        PickupTracker tracker;
        bool running;

        /// <summary>The run's pickup count, available once Start has run.</summary>
        public PickupTracker Tracker => tracker;

        /// <summary>The run clock, available once Start has run.</summary>
        public RunTimer Timer => timer;

        /// <summary>The countdown label, settable for runtime wiring and tests.</summary>
        public Text TimerText
        {
            get => timerText;
            set => timerText = value;
        }

        /// <summary>The pickup counter label, settable for runtime wiring and tests.</summary>
        public Text CounterText
        {
            get => counterText;
            set => counterText = value;
        }

        /// <summary>True while a run is in progress.</summary>
        public bool IsRunning => running;

        /// <summary>Fires once when every item has been collected.</summary>
        public event Action Won;

        /// <summary>Fires once when the timer expires mid-run.</summary>
        public event Action Lost;

        void Start()
        {
            SetupTracker();
        }

        void SetupTracker()
        {
            int itemCount = FindObjectsByType<Collectible>(FindObjectsInactive.Exclude).Length;
            tracker = new PickupTracker(itemCount);
            tracker.Changed += (collected, total) =>
            {
                if (counterText != null)
                {
                    counterText.text = collected + "/" + total;
                }
            };
            tracker.Completed += Win;

            if (counterText != null)
            {
                counterText.text = "0/" + itemCount;
            }
        }

        /// <summary>Re-enables every collectible and starts a fresh run in place.</summary>
        public void Restart()
        {
            foreach (var item in FindObjectsByType<Collectible>(FindObjectsInactive.Include))
            {
                item.ResetForRestart();
            }

            SetupTracker();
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

            if (timer != null && timerText != null)
            {
                timerText.text = FormatClock(timer.Remaining);
            }
        }

        /// <summary>Formats remaining seconds as m:ss for the HUD, rounding up.</summary>
        public static string FormatClock(float seconds)
        {
            int total = Mathf.CeilToInt(Mathf.Max(0f, seconds));
            return (total / 60) + ":" + (total % 60).ToString("00");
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