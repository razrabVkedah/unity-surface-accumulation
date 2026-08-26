using SurfaceAccumulation.Surface;
using UnityEngine;

namespace SurfaceAccumulation.Brush
{
    public sealed class SurfaceAccumulator : MonoBehaviour
    {
        private static readonly int[] KernelOffsetX =
        {
            -1, 0, 1,
            -1, 0, 1,
            -1, 0, 1
        };

        private static readonly int[] KernelOffsetZ =
        {
            -1, -1, -1,
             0,  0,  0,
             1,  1,  1
        };

        private static readonly float[] SmoothKernelWeights =
        {
            1f / 16f, 2f / 16f, 1f / 16f,
            2f / 16f, 4f / 16f, 2f / 16f,
            1f / 16f, 2f / 16f, 1f / 16f
        };

        [Header("References")]
        [SerializeField] private ChunkedSurface surface;

        [Header("Accumulation")]
        [SerializeField, Min(0f)] private float accumulationSpeed = 1f;
        [SerializeField, Range(0f, 1f)] private float smoothingStrength = 0.35f;

        public void AccumulateSweep(
            Vector2 previousPosition,
            Vector2 currentPosition,
            float previousRadius,
            float currentRadius,
            float deltaTime)
        {
            if (previousRadius <= 0f ||
                currentRadius <= 0f ||
                deltaTime <= 0f)
            {
                return;
            }

            var travelDistance = Vector2.Distance(
                previousPosition,
                currentPosition);

            var sampleSpacing = surface.CellSize * 0.5f;

            var sampleCount = Mathf.Max(
                1,
                Mathf.CeilToInt(travelDistance / sampleSpacing));

            var sampleDeltaTime = deltaTime / sampleCount;

            for (var i = 0; i < sampleCount; i++)
            {
                var t = (i + 0.5f) / sampleCount;

                var samplePosition = Vector2.Lerp(
                    previousPosition,
                    currentPosition,
                    t);

                var sampleRadius = Mathf.Lerp(
                    previousRadius,
                    currentRadius,
                    t);

                AccumulateSample(
                    samplePosition,
                    sampleRadius,
                    sampleDeltaTime);
            }
        }

        private void AccumulateSample(
            Vector2 position,
            float radius,
            float deltaTime)
        {
            var cellSize = surface.CellSize;

            var minX = Mathf.Max(
                0,
                Mathf.CeilToInt((position.x - radius) / cellSize));

            var maxX = Mathf.Min(
                surface.CellsX,
                Mathf.FloorToInt((position.x + radius) / cellSize));

            var minZ = Mathf.Max(
                0,
                Mathf.CeilToInt((position.y - radius) / cellSize));

            var maxZ = Mathf.Min(
                surface.CellsZ,
                Mathf.FloorToInt((position.y + radius) / cellSize));

            var radiusSquared = radius * radius;

            for (var z = minZ; z <= maxZ; z++)
            {
                var sampleZ = z * cellSize;
                var deltaZ = sampleZ - position.y;

                for (var x = minX; x <= maxX; x++)
                {
                    var sampleX = x * cellSize;
                    var deltaX = sampleX - position.x;

                    var distanceSquared =
                        deltaX * deltaX +
                        deltaZ * deltaZ;

                    if (distanceSquared > radiusSquared)
                    {
                        continue;
                    }

                    var normalizedDistanceSquared =
                        distanceSquared / radiusSquared;

                    var influence = Mathf.Sqrt(
                        1f - normalizedDistanceSquared);

                    var amount =
                        accumulationSpeed *
                        influence *
                        deltaTime;

                    ApplySmoothedAccumulation(x, z, amount);
                }
            }
        }

        private void ApplySmoothedAccumulation(
            int centerX,
            int centerZ,
            float amount)
        {
            var totalWeight = 0f;

            for (var i = 0; i < 9; i++)
            {
                var sampleX = centerX + KernelOffsetX[i];
                var sampleZ = centerZ + KernelOffsetZ[i];

                if (!IsInsideSurface(sampleX, sampleZ))
                {
                    continue;
                }

                totalWeight += GetBlendedKernelWeight(i);
            }

            if (totalWeight <= 0f)
            {
                return;
            }

            for (var i = 0; i < 9; i++)
            {
                var sampleX = centerX + KernelOffsetX[i];
                var sampleZ = centerZ + KernelOffsetZ[i];

                if (!IsInsideSurface(sampleX, sampleZ))
                {
                    continue;
                }

                var normalizedWeight =
                    GetBlendedKernelWeight(i) / totalWeight;

                surface.AddHeight(
                    sampleX,
                    sampleZ,
                    amount * normalizedWeight);
            }
        }

        private float GetBlendedKernelWeight(int kernelIndex)
        {
            var sharpWeight = kernelIndex == 4 ? 1f : 0f;
            var smoothWeight = SmoothKernelWeights[kernelIndex];

            return Mathf.Lerp(
                sharpWeight,
                smoothWeight,
                smoothingStrength);
        }

        private bool IsInsideSurface(int x, int z)
        {
            return x >= 0 &&
                   x <= surface.CellsX &&
                   z >= 0 &&
                   z <= surface.CellsZ;
        }
    }
}