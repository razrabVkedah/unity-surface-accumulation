using System;

namespace SurfaceAccumulation.Surface
{
    public sealed class HeightField
    {
        private readonly float[] _heights;

        public int CellsX { get; }
        public int CellsZ { get; }

        public int SamplesX => CellsX + 1;
        public int SamplesZ => CellsZ + 1;

        public HeightField(int cellsX, int cellsZ)
        {
            if (cellsX <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cellsX));
            }

            if (cellsZ <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cellsZ));
            }

            CellsX = cellsX;
            CellsZ = cellsZ;

            _heights = new float[SamplesX * SamplesZ];
        }

        public float GetHeight(int x, int z)
        {
            return _heights[GetIndex(x, z)];
        }

        public void SetHeight(int x, int z, float height)
        {
            _heights[GetIndex(x, z)] = height;
        }

        public void AddHeight(int x, int z, float amount)
        {
            var index = GetIndex(x, z);
            _heights[index] += amount;
        }

        public void Reset()
        {
            Array.Clear(_heights, 0, _heights.Length);
        }

        private int GetIndex(int x, int z)
        {
            if (x < 0 || x >= SamplesX)
            {
                throw new ArgumentOutOfRangeException(nameof(x));
            }

            if (z < 0 || z >= SamplesZ)
            {
                throw new ArgumentOutOfRangeException(nameof(z));
            }

            return z * SamplesX + x;
        }
    }
}