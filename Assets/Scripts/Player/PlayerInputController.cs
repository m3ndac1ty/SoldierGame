using UnityEngine;
using SoldierGame.Core;

namespace SoldierGame.Player
{
    /// <summary>
    /// Translates a horizontal touch/mouse drag into a world-space horizontal delta
    /// for the squad. Works with mouse in the editor and touch on device with the
    /// same code path. Movement is drag-relative (finger moves the squad), which is
    /// the standard feel for this genre.
    /// </summary>
    public class PlayerInputController : MonoBehaviour
    {
        [Tooltip("World units the squad moves per full screen-width of drag.")]
        public float dragWorldWidth = 10f;

        private bool _dragging;
        private float _lastPointerX;

        /// <summary>World-space X delta requested this frame (0 when not dragging).</summary>
        public float HorizontalDelta { get; private set; }

        private void Update()
        {
            HorizontalDelta = 0f;

            // Only steer while actively playing.
            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
            {
                _dragging = false;
                return;
            }

            if (TryGetPointer(out bool down, out bool held, out float x))
            {
                if (down)
                {
                    _dragging = true;
                    _lastPointerX = x;
                }
                else if (held && _dragging)
                {
                    float pixelDelta = x - _lastPointerX;
                    _lastPointerX = x;
                    HorizontalDelta = pixelDelta / Screen.width * dragWorldWidth;
                }
                else
                {
                    _dragging = false;
                }
            }
            else
            {
                _dragging = false;
            }
        }

        /// <summary>Unifies touch and mouse into (pressedThisFrame, isHeld, screenX).</summary>
        private bool TryGetPointer(out bool down, out bool held, out float x)
        {
            down = held = false;
            x = 0f;

            if (Input.touchCount > 0)
            {
                Touch t = Input.GetTouch(0);
                x = t.position.x;
                down = t.phase == TouchPhase.Began;
                held = t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary;
                return true;
            }

            // Editor / standalone fallback: mouse.
            if (Input.GetMouseButton(0) || Input.GetMouseButtonDown(0))
            {
                x = Input.mousePosition.x;
                down = Input.GetMouseButtonDown(0);
                held = Input.GetMouseButton(0) && !down;
                return true;
            }

            return false;
        }
    }
}
