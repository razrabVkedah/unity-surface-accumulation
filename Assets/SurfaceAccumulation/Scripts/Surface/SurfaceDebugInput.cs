using UnityEngine;
using UnityEngine.InputSystem;

namespace SurfaceAccumulation.Surface
{
    public sealed class SurfaceDebugInput : MonoBehaviour
    {
        [SerializeField] private RegularSurfaceMesh surface;
        [SerializeField, Min(0f)] private float heightSpeed = 1f;

        private void Update()
        {
            var keyboard = Keyboard.current;

            if (keyboard == null)
            {
                return;
            }

            if (keyboard.spaceKey.isPressed)
            {
                RaiseCenterSample();
            }

            if (keyboard.rKey.wasPressedThisFrame)
            {
                surface.ResetSurface();
            }
        }

        private void RaiseCenterSample()
        {
            var centerX = surface.CellsX / 2;
            var centerZ = surface.CellsZ / 2;

            surface.AddHeight(
                centerX,
                centerZ,
                heightSpeed * Time.deltaTime);
        }
    }
}