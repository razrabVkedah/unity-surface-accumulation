using UnityEngine;
using UnityEngine.Rendering;

namespace SurfaceAccumulation.Surface
{
    [RequireComponent(typeof(MeshFilter))]
    [RequireComponent(typeof(MeshRenderer))]
    public sealed class RegularSurfaceMesh : MonoBehaviour
    {
        [Header("Surface")]
        [SerializeField, Min(1)] private int cellsX = 64;
        [SerializeField, Min(1)] private int cellsZ = 64;
        [SerializeField, Min(0.001f)] private float cellSize = 0.25f;

        private HeightField _heightField;
        private Mesh _mesh;
        private Vector3[] _vertices;
        private Vector2[] _uvs;
        private int[] _triangles;

        public int CellsX => cellsX;
        public int CellsZ => cellsZ;

        private void Awake()
        {
            Initialize();
        }

        public void AddHeight(int x, int z, float amount)
        {
            _heightField.AddHeight(x, z, amount);
            UpdateVertexHeight(x, z);
            ApplyGeometryChanges();
        }

        public void ResetSurface()
        {
            _heightField.Reset();

            UpdateAllVertexHeights();
            ApplyGeometryChanges();
        }

        private void Initialize()
        {
            _heightField = new HeightField(cellsX, cellsZ);

            CreateVertexData();
            CreateTriangleData();
            CreateMesh();
        }

        private void CreateVertexData()
        {
            var samplesX = cellsX + 1;
            var samplesZ = cellsZ + 1;
            var vertexCount = samplesX * samplesZ;

            _vertices = new Vector3[vertexCount];
            _uvs = new Vector2[vertexCount];

            for (var z = 0; z < samplesZ; z++)
            {
                for (var x = 0; x < samplesX; x++)
                {
                    var index = GetVertexIndex(x, z);

                    _vertices[index] = new Vector3(
                        x * cellSize,
                        0f,
                        z * cellSize);

                    _uvs[index] = new Vector2(
                        (float)x / cellsX,
                        (float)z / cellsZ);
                }
            }
        }

        private void CreateTriangleData()
        {
            _triangles = new int[cellsX * cellsZ * 6];

            var triangleIndex = 0;

            for (var z = 0; z < cellsZ; z++)
            {
                for (var x = 0; x < cellsX; x++)
                {
                    var bottomLeft = GetVertexIndex(x, z);
                    var bottomRight = GetVertexIndex(x + 1, z);
                    var topLeft = GetVertexIndex(x, z + 1);
                    var topRight = GetVertexIndex(x + 1, z + 1);

                    _triangles[triangleIndex++] = bottomLeft;
                    _triangles[triangleIndex++] = topLeft;
                    _triangles[triangleIndex++] = topRight;

                    _triangles[triangleIndex++] = bottomLeft;
                    _triangles[triangleIndex++] = topRight;
                    _triangles[triangleIndex++] = bottomRight;
                }
            }
        }

        private void CreateMesh()
        {
            _mesh = new Mesh
            {
                name = "Regular Surface Mesh",
                indexFormat = IndexFormat.UInt32
            };

            _mesh.MarkDynamic();

            _mesh.vertices = _vertices;
            _mesh.uv = _uvs;
            _mesh.triangles = _triangles;

            _mesh.RecalculateNormals();
            _mesh.RecalculateBounds();

            var meshFilter = GetComponent<MeshFilter>();
            meshFilter.sharedMesh = _mesh;
        }

        private void UpdateVertexHeight(int x, int z)
        {
            var index = GetVertexIndex(x, z);
            var vertex = _vertices[index];

            vertex.y = _heightField.GetHeight(x, z);

            _vertices[index] = vertex;
        }

        private void UpdateAllVertexHeights()
        {
            for (var z = 0; z <= cellsZ; z++)
            {
                for (var x = 0; x <= cellsX; x++)
                {
                    UpdateVertexHeight(x, z);
                }
            }
        }

        private void ApplyGeometryChanges()
        {
            _mesh.vertices = _vertices;

            _mesh.RecalculateNormals();
            _mesh.RecalculateBounds();
        }

        private int GetVertexIndex(int x, int z)
        {
            return z * (cellsX + 1) + x;
        }
    }
}