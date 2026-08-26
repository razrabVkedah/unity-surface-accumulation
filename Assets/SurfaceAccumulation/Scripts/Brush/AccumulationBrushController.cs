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
        [SerializeField] private InputActionReference resetAction;

        [Header("Brush")]
        [SerializeField, Min(0f)] private float movementSpeed = 5f;
        [SerializeField, Min(0.01f)] private float baseRadius = 1.5f;
        [SerializeField, Min(0f)] private float radiusAmplitude = 0.5f;
        [SerializeField, Min(0f)] private float radiusFrequency = 0.5f;
        [SerializeField] private AnimationCurve radiusCurve =
            AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        private Vector2 _surfacePosition;
        private Vector2 _previousSurfacePosition;

        private float _radius;
        private float _previousRadius;

        public Vector2 SurfacePosition => _surfacePosition;
        public float Radius => _radius;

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
            InitializeRadius();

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

            if (resetAction != null)
            {
                resetAction.action.Enable();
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

            if (resetAction != null)
            {
                resetAction.action.Disable();
            }
        }

        private void Update()
        {
            _previousSurfacePosition = _surfacePosition;
            _previousRadius = _radius;

            UpdateMovement();
            UpdateRadius();
            UpdateAccumulation();
            UpdateReset();
        }

        private void InitializePosition()
        {
            _surfacePosition = new Vector2(
                surface.SurfaceWidth * 0.5f,
                surface.SurfaceDepth * 0.5f);

            _previousSurfacePosition = _surfacePosition;
        }

        private void InitializeRadius()
        {
            _radius = EvaluateRadius();
            _previousRadius = _radius;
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

        private void UpdateRadius()
        {
            _radius = EvaluateRadius();
            UpdateVisual();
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
                _previousRadius,
                _radius,
                Time.deltaTime);
        }

        private void UpdateReset()
        {
            if (resetAction == null)
            {
                return;
            }

            if (!resetAction.action.WasPressedThisFrame())
            {
                return;
            }

            surface.ResetSurface();
        }

        private float EvaluateRadius()
        {
            var phase = Mathf.Repeat(
                Time.time * radiusFrequency,
                1f);

            var curveValue = radiusCurve.Evaluate(phase);

            return Mathf.Max(
                0.01f,
                baseRadius + radiusAmplitude * curveValue);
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

            var diameter = _radius * 2f;

            brushVisual.localScale =
                Vector3.one * diameter;
        }
    }
}