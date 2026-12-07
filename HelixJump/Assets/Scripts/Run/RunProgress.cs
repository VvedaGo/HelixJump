using System;
using System.Collections.Generic;

namespace HelixJump.Gameplay
{
    public sealed class RunProgress
    {
        private readonly float[] _floorClearHeights;
        private readonly float _lossHeight;

        public int FloorsPassed { get; private set; }
        public int FloorCount => _floorClearHeights.Length;
        public RunStatus Status { get; private set; } = RunStatus.Playing;

        public RunProgress(IReadOnlyList<float> floorClearHeights, float lossHeight)
        {
            if (floorClearHeights == null)
                throw new ArgumentNullException(nameof(floorClearHeights));

            _floorClearHeights = new float[floorClearHeights.Count];
            _lossHeight = lossHeight;
            for (int i = 0; i < _floorClearHeights.Length; i++)
            {
                float height = floorClearHeights[i];
                if (height <= lossHeight || (i > 0 && height >= _floorClearHeights[i - 1]))
                    throw new ArgumentException("Floor heights must descend and remain above the loss height.", nameof(floorClearHeights));

                _floorClearHeights[i] = height;
            }
        }

        public void ObserveHeight(float height)
        {
            if (Status != RunStatus.Playing)
                return;

            while (FloorsPassed < FloorCount && height < _floorClearHeights[FloorsPassed])
                FloorsPassed++;

            if (height < _lossHeight)
                Status = RunStatus.Lost;
        }

        public bool TryWin()
        {
            if (Status != RunStatus.Playing || FloorsPassed != FloorCount)
                return false;

            Status = RunStatus.Won;
            return true;
        }
    }
}
