using UnityEngine;

namespace SurfaceAccumulation.Surface
{
    public sealed class ChunkedSurface : MonoBehaviour
    {
        [Header("Surface")]
        [SerializeField, Min(1)] private int cellsX = 64;
        [SerializeField, Min(1)] private int cellsZ = 64;
        [SerializeField, Min(0.001f)] private float cellSize = 0.25f;

        [Header("Chunks")]
        [SerializeField, Min(1)] private int chunkCells = 16;

        [Header("Rendering")]
        [SerializeField] private Material surfaceMaterial;

        private HeightField _heightField;
        private SurfaceChunk[] _chunks;
        private bool[] _dirtyChunks;

        private int _chunkCountX;
        private int _chunkCountZ;

        public int CellsX => cellsX;
        public int CellsZ => cellsZ;
        public float CellSize => cellSize;
        public float SurfaceWidth => cellsX * cellSize;
        public float SurfaceDepth => cellsZ * cellSize;

        private void Awake()
        {
            Initialize();
        }

        private void LateUpdate()
        {
            RefreshDirtyChunks();
        }

        private void OnDestroy()
        {
            DisposeChunks();
        }

        public void AddHeight(int x, int z, float amount)
        {
            _heightField.AddHeight(x, z, amount);
            MarkChunksDirtyForSample(x, z);
        }

        public void ResetSurface()
        {
            _heightField.Reset();
            MarkAllChunksDirty();
        }

        public Vector3 SurfaceToWorldPosition(Vector2 surfacePosition)
        {
            var localPosition = new Vector3(
                surfacePosition.x,
                0f,
                surfacePosition.y);

            return transform.TransformPoint(localPosition);
        }

        private void Initialize()
        {
            _heightField = new HeightField(cellsX, cellsZ);
            CreateChunks();
        }

        private void CreateChunks()
        {
            _chunkCountX = Mathf.CeilToInt((float)cellsX / chunkCells);
            _chunkCountZ = Mathf.CeilToInt((float)cellsZ / chunkCells);

            var chunkCount = _chunkCountX * _chunkCountZ;

            _chunks = new SurfaceChunk[chunkCount];
            _dirtyChunks = new bool[chunkCount];

            var chunkIndex = 0;

            for (var chunkZ = 0; chunkZ < _chunkCountZ; chunkZ++)
            {
                for (var chunkX = 0; chunkX < _chunkCountX; chunkX++)
                {
                    var startCellX = chunkX * chunkCells;
                    var startCellZ = chunkZ * chunkCells;

                    var remainingCellsX = cellsX - startCellX;
                    var remainingCellsZ = cellsZ - startCellZ;

                    var currentCellsX = Mathf.Min(chunkCells, remainingCellsX);
                    var currentCellsZ = Mathf.Min(chunkCells, remainingCellsZ);

                    _chunks[chunkIndex++] = new SurfaceChunk(
                        transform,
                        _heightField,
                        surfaceMaterial,
                        startCellX,
                        startCellZ,
                        currentCellsX,
                        currentCellsZ,
                        cellSize,
                        chunkX,
                        chunkZ);
                }
            }
        }

        private void MarkChunksDirtyForSample(int sampleX, int sampleZ)
        {
            var maxChunkX = Mathf.Min(sampleX / chunkCells, _chunkCountX - 1);
            var maxChunkZ = Mathf.Min(sampleZ / chunkCells, _chunkCountZ - 1);

            var minChunkX = maxChunkX;
            var minChunkZ = maxChunkZ;

            if (sampleX > 0 &&
                sampleX < cellsX &&
                sampleX % chunkCells == 0)
            {
                minChunkX--;
            }

            if (sampleZ > 0 &&
                sampleZ < cellsZ &&
                sampleZ % chunkCells == 0)
            {
                minChunkZ--;
            }

            var dirtyMinChunkX = Mathf.Max(minChunkX - 1, 0);
            var dirtyMaxChunkX = Mathf.Min(maxChunkX + 1, _chunkCountX - 1);
            var dirtyMinChunkZ = Mathf.Max(minChunkZ - 1, 0);
            var dirtyMaxChunkZ = Mathf.Min(maxChunkZ + 1, _chunkCountZ - 1);

            for (var chunkZ = dirtyMinChunkZ; chunkZ <= dirtyMaxChunkZ; chunkZ++)
            {
                for (var chunkX = dirtyMinChunkX; chunkX <= dirtyMaxChunkX; chunkX++)
                {
                    MarkChunkDirty(chunkX, chunkZ);
                }
            }
        }

        private void MarkChunkDirty(int chunkX, int chunkZ)
        {
            var index = GetChunkIndex(chunkX, chunkZ);
            _dirtyChunks[index] = true;
        }

        private void MarkAllChunksDirty()
        {
            for (var i = 0; i < _dirtyChunks.Length; i++)
            {
                _dirtyChunks[i] = true;
            }
        }

        private void RefreshDirtyChunks()
        {
            for (var i = 0; i < _chunks.Length; i++)
            {
                if (!_dirtyChunks[i])
                {
                    continue;
                }

                _chunks[i].Refresh();
                _dirtyChunks[i] = false;
            }
        }

        private int GetChunkIndex(int chunkX, int chunkZ)
        {
            return chunkZ * _chunkCountX + chunkX;
        }

        private void DisposeChunks()
        {
            if (_chunks == null)
            {
                return;
            }

            for (var i = 0; i < _chunks.Length; i++)
            {
                _chunks[i].Dispose();
            }
        }
    }
}