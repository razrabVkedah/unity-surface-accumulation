using UnityEngine;
using UnityEngine.Rendering;

namespace SurfaceAccumulation.Surface
{
    public sealed class SurfaceChunk
    {
        private readonly HeightField _heightField;
        private readonly int _startCellX;
        private readonly int _startCellZ;
        private readonly int _cellsX;
        private readonly int _cellsZ;
        private readonly float _cellSize;

        private readonly GameObject _gameObject;
        private readonly Mesh _mesh;
        private readonly Vector3[] _vertices;
        private readonly Vector3[] _normals;
        private readonly Vector2[] _uvs;
        private readonly int[] _triangles;

        public SurfaceChunk(
            Transform parent,
            HeightField heightField,
            Material material,
            int startCellX,
            int startCellZ,
            int cellsX,
            int cellsZ,
            float cellSize,
            int chunkX,
            int chunkZ)
        {
            _heightField = heightField;
            _startCellX = startCellX;
            _startCellZ = startCellZ;
            _cellsX = cellsX;
            _cellsZ = cellsZ;
            _cellSize = cellSize;

            _gameObject = new GameObject($"Chunk_{chunkX}_{chunkZ}");
            _gameObject.transform.SetParent(parent, false);
            _gameObject.transform.localPosition = new Vector3(
                startCellX * cellSize,
                0f,
                startCellZ * cellSize);

            var meshFilter = _gameObject.AddComponent<MeshFilter>();
            var meshRenderer = _gameObject.AddComponent<MeshRenderer>();

            meshRenderer.sharedMaterial = material;

            var samplesX = _cellsX + 1;
            var samplesZ = _cellsZ + 1;

            _vertices = new Vector3[samplesX * samplesZ];
            _normals = new Vector3[samplesX * samplesZ];
            _uvs = new Vector2[samplesX * samplesZ];
            _triangles = new int[_cellsX * _cellsZ * 6];

            CreateVertexData();
            CreateTriangleData();

            _mesh = new Mesh
            {
                name = $"Surface Chunk {chunkX} {chunkZ}",
                indexFormat = IndexFormat.UInt32
            };

            _mesh.MarkDynamic();

            _mesh.vertices = _vertices;
            _mesh.normals = _normals;
            _mesh.uv = _uvs;
            _mesh.triangles = _triangles;
            _mesh.RecalculateBounds();

            meshFilter.sharedMesh = _mesh;

            Refresh();
        }

        public void Refresh()
        {
            UpdateVertexHeights();
            UpdateNormals();

            _mesh.vertices = _vertices;
            _mesh.normals = _normals;
            _mesh.RecalculateBounds();
        }

        public void Dispose()
        {
            if (_mesh != null)
            {
                Object.Destroy(_mesh);
            }
        }

        private void CreateVertexData()
        {
            for (var localZ = 0; localZ <= _cellsZ; localZ++)
            {
                for (var localX = 0; localX <= _cellsX; localX++)
                {
                    var index = GetLocalVertexIndex(localX, localZ);

                    var globalX = _startCellX + localX;
                    var globalZ = _startCellZ + localZ;

                    _vertices[index] = new Vector3(
                        localX * _cellSize,
                        0f,
                        localZ * _cellSize);

                    _uvs[index] = new Vector2(
                        (float)globalX / _heightField.CellsX,
                        (float)globalZ / _heightField.CellsZ);
                }
            }
        }

        private void CreateTriangleData()
        {
            var triangleIndex = 0;

            for (var z = 0; z < _cellsZ; z++)
            {
                for (var x = 0; x < _cellsX; x++)
                {
                    var bottomLeft = GetLocalVertexIndex(x, z);
                    var bottomRight = GetLocalVertexIndex(x + 1, z);
                    var topLeft = GetLocalVertexIndex(x, z + 1);
                    var topRight = GetLocalVertexIndex(x + 1, z + 1);

                    _triangles[triangleIndex++] = bottomLeft;
                    _triangles[triangleIndex++] = topLeft;
                    _triangles[triangleIndex++] = topRight;

                    _triangles[triangleIndex++] = bottomLeft;
                    _triangles[triangleIndex++] = topRight;
                    _triangles[triangleIndex++] = bottomRight;
                }
            }
        }

        private void UpdateVertexHeights()
        {
            for (var localZ = 0; localZ <= _cellsZ; localZ++)
            {
                for (var localX = 0; localX <= _cellsX; localX++)
                {
                    var index = GetLocalVertexIndex(localX, localZ);

                    var globalX = _startCellX + localX;
                    var globalZ = _startCellZ + localZ;

                    var vertex = _vertices[index];
                    vertex.y = _heightField.GetHeight(globalX, globalZ);

                    _vertices[index] = vertex;
                }
            }
        }

        private void UpdateNormals()
        {
            for (var localZ = 0; localZ <= _cellsZ; localZ++)
            {
                for (var localX = 0; localX <= _cellsX; localX++)
                {
                    var index = GetLocalVertexIndex(localX, localZ);

                    var globalX = _startCellX + localX;
                    var globalZ = _startCellZ + localZ;

                    _normals[index] = CalculateNormal(globalX, globalZ);
                }
            }
        }

        private Vector3 CalculateNormal(int x, int z)
        {
            var leftX = Mathf.Max(x - 1, 0);
            var rightX = Mathf.Min(x + 1, _heightField.CellsX);
            var backZ = Mathf.Max(z - 1, 0);
            var forwardZ = Mathf.Min(z + 1, _heightField.CellsZ);

            var leftHeight = _heightField.GetHeight(leftX, z);
            var rightHeight = _heightField.GetHeight(rightX, z);
            var backHeight = _heightField.GetHeight(x, backZ);
            var forwardHeight = _heightField.GetHeight(x, forwardZ);

            var dx = rightHeight - leftHeight;
            var dz = forwardHeight - backHeight;

            var normal = new Vector3(
                -dx,
                2f * _cellSize,
                -dz);

            return normal.normalized;
        }

        private int GetLocalVertexIndex(int x, int z)
        {
            return z * (_cellsX + 1) + x;
        }
    }
}