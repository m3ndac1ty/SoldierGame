using UnityEngine;

namespace SoldierGame.Player
{
    /// <summary>
    /// Third-person chase camera positioned behind and above the squad. Follows the
    /// squad's forward (Z) progress tightly and its sideways (X) motion loosely so
    /// the action stays centred without feeling jerky.
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0f, 7.5f, -7.5f);
        public float followZ = 12f;   // higher = snappier forward follow
        public float followX = 4f;    // lower = lazier sideways follow
        public float pitch = 28f;     // downward tilt in degrees

        private void Start()
        {
            transform.rotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 desired = target.position + offset;
            Vector3 pos = transform.localPosition;

            // Base position (before EffectsManager shake, which adds on top in its
            // own LateUpdate). We drive localPosition so shake and follow compose.
            pos.z = Mathf.Lerp(pos.z, desired.z, followZ * Time.deltaTime);
            pos.x = Mathf.Lerp(pos.x, desired.x, followX * Time.deltaTime);
            pos.y = Mathf.Lerp(pos.y, desired.y, followZ * Time.deltaTime);

            transform.localPosition = pos;
        }
    }
}
