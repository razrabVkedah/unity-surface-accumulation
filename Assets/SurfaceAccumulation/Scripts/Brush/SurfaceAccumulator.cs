using SurfaceAccumulation.Surface;
using UnityEngine;

namespace SurfaceAccumulation.Brush
{
    public sealed class SurfaceAccumulator : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ChunkedSurface surface;

        [Header("Accumulation")]
        [SerializeField, Min(0f)] private float accumulationSpeed = 1f;

        public void Accumulate(Vector2 position, float radius, float deltaTime)
        {
            if (radius <= 0f || deltaTime <= 0f)
            {
                return;
            }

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

                    surface.AddHeight(x, z, amount);
                }
            }
        }
    }
}