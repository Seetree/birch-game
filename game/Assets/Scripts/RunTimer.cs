namespace Birch.Game
{
    using System;

    /// <summary>
    /// Counts a run down against its time limit. Pure logic with no Unity
    /// dependencies so it stays testable in EditMode without a scene.
    /// </summary>
    public sealed class RunTimer
    {
        /// <summary>The run's time limit in seconds.</summary>
        public float Duration { get; }

        /// <summary>Seconds left in the run. Never drops below zero.</summary>
        public float Remaining { get; private set; }

        /// <summary>True once <see cref="Remaining"/> has reached zero.</summary>
        public bool IsExpired => Remaining <= 0f;

        /// <summary>Fires once, on the tick that takes the clock to zero.</summary>
        public event Action Expired;

        public RunTimer(float durationSeconds)
        {
            Duration = durationSeconds;
            Remaining = durationSeconds > 0f ? durationSeconds : 0f;
        }

        /// <summary>
        /// Advances the clock by <paramref name="deltaSeconds"/>. Non-positive
        /// deltas and ticks after expiry are ignored.
        /// </summary>
        public void Tick(float deltaSeconds)
        {
            if (IsExpired || deltaSeconds <= 0f)
            {
                return;
            }

            float next = Remaining - deltaSeconds;
            if (next <= 0f)
            {
                Remaining = 0f;
                Expired?.Invoke();
            }
            else
            {
                Remaining = next;
            }
        }
    }
}