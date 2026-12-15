namespace Birch.Game
{
    using System;

    /// <summary>
    /// Counts collected items for a run and announces completion. Pure logic;
    /// the collectible component calls <see cref="Collect"/> on each pickup.
    /// </summary>
    public sealed class PickupTracker
    {
        /// <summary>How many items the run contains.</summary>
        public int Total { get; }

        /// <summary>Items collected so far. Never exceeds <see cref="Total"/>.</summary>
        public int Collected { get; private set; }

        /// <summary>True when every item is collected. Empty runs never complete.</summary>
        public bool AllCollected => Total > 0 && Collected >= Total;

        /// <summary>Fires after each valid collect with the new collected and total counts.</summary>
        public event Action<int, int> Changed;

        /// <summary>Fires once, on the collect that completes the set.</summary>
        public event Action Completed;

        public PickupTracker(int total)
        {
            Total = total > 0 ? total : 0;
            Collected = 0;
        }

        /// <summary>
        /// Records one collected item. Collects beyond <see cref="Total"/> are
        /// ignored so duplicate trigger hits cannot overcount.
        /// </summary>
        public void Collect()
        {
            if (Collected >= Total)
            {
                return;
            }

            Collected++;
            Changed?.Invoke(Collected, Total);

            if (AllCollected)
            {
                Completed?.Invoke();
            }
        }
    }
}