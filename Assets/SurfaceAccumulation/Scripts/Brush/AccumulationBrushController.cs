using SurfaceAccumulation.Surface;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SurfaceAccumulation.Brush
{
    public sealed class AccumulationBrushController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ChunkedSurface surface;
        [SerializeField] private SurfaceAccumulator accumulator;
        [SerializeField] private Transform brushVisual;
        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private InputActionReference accumulateAction;

        [Header("Brush")]
        [SerializeField, Min(0f)] private float movementSpeed = 5f;
        [SerializeField, Min(0.01f)] private float baseRadius = 1.5f;

        private Vector2 _surfacePosition;
        private Vector2 _previousSurfacePosition;

        public Vector2 SurfacePosition => _surfacePosition;
        public float Radius => baseRadius;

        private void Awake()
        {
            if (surface == null)
            {
                Debug.LogError(
                    "Surface reference is not assigned.",
                    this);

                enabled = false;
                return;
            }

            if (accumulator == null)
            {
                Debug.LogError(
                    "Accumulator reference is not assigned.",
                    this);

                enabled = false;
                return;
            }

            InitializePosition();
            UpdateTransform();
            UpdateVisual();
        }

        private void OnEnable()
        {
            if (moveAction != null)
            {
                moveAction.action.Enable();
            }

            if (accumulateAction != null)
            {
                accumulateAction.action.Enable();
            }
        }

        private void OnDisable()
        {
            if (moveAction != null)
            {
                moveAction.action.Disable();
            }

            if (accumulateAction != null)
            {
                accumulateAction.action.Disable();
            }
        }

        private void Update()
        {
            _previousSurfacePosition = _surfacePosition;

            UpdateMovement();
            UpdateAccumulation();
        }

        private void InitializePosition()
        {
            _surfacePosition = new Vector2(
                surface.SurfaceWidth * 0.5f,
                surface.SurfaceDepth * 0.5f);

            _previousSurfacePosition = _surfacePosition;
        }

        private void UpdateMovement()
        {
            if (moveAction == null)
            {
                return;
            }

            var input = moveAction.action.ReadValue<Vector2>();
            input = Vector2.ClampMagnitude(input, 1f);

            if (input.sqrMagnitude <= 0f)
            {
                return;
            }

            var movement =
                input *
                movementSpeed *
                Time.deltaTime;

            _surfacePosition += movement;

            ClampPosition();
            UpdateTransform();
        }

        private void UpdateAccumulation()
        {
            if (accumulateAction == null)
            {
                return;
            }

            if (!accumulateAction.action.IsPressed())
            {
                return;
            }

            accumulator.AccumulateSweep(
                _previousSurfacePosition,
                _surfacePosition,
                baseRadius,
                Time.deltaTime);
        }

        private void ClampPosition()
        {
            _surfacePosition.x = Mathf.Clamp(
                _surfacePosition.x,
                0f,
                surface.SurfaceWidth);

            _surfacePosition.y = Mathf.Clamp(
                _surfacePosition.y,
                0f,
                surface.SurfaceDepth);
        }

        private void UpdateTransform()
        {
            transform.position =
                surface.SurfaceToWorldPosition(_surfacePosition);
        }

        private void UpdateVisual()
        {
            if (brushVisual == null)
            {
                return;
            }

            var diameter = baseRadius * 2f;

            brushVisual.localScale =
                Vector3.one * diameter;
        }
    }
}