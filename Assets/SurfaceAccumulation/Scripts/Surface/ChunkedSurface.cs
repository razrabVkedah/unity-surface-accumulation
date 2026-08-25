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

        public int CellsX => cellsX;
        public int CellsZ => cellsZ;

        private void Awake()
        {
            Initialize();
        }

        private void OnDestroy()
        {
            DisposeChunks();
        }

        public void AddHeight(int x, int z, float amount)
        {
            _heightField.AddHeight(x, z, amount);

            RefreshAllChunks();
        }

        public void ResetSurface()
        {
            _heightField.Reset();

            RefreshAllChunks();
        }

        private void Initialize()
        {
            _heightField = new HeightField(cellsX, cellsZ);

            CreateChunks();
        }

        private void CreateChunks()
        {
            var chunkCountX = Mathf.CeilToInt((float)cellsX / chunkCells);
            var chunkCountZ = Mathf.CeilToInt((float)cellsZ / chunkCells);

            _chunks = new SurfaceChunk[chunkCountX * chunkCountZ];

            var chunkIndex = 0;

            for (var chunkZ = 0; chunkZ < chunkCountZ; chunkZ++)
            {
                for (var chunkX = 0; chunkX < chunkCountX; chunkX++)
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

        private void RefreshAllChunks()
        {
            for (var i = 0; i < _chunks.Length; i++)
            {
                _chunks[i].Refresh();
            }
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