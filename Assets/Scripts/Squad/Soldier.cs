using UnityEngine;
using SoldierGame.Core;

namespace SoldierGame.Squad
{
    /// <summary>
    /// A single visual squad member. Owns its capsule visual and a small run-bob
    /// animation. Soldiers are lightweight and pooled by the SquadController; the
    /// authoritative squad size is a number, these are just its visible avatars.
    /// </summary>
    public class Soldier : MonoBehaviour
    {
        private Vector3 _targetLocalPos;
        private float _bobPhase;
        private Transform _visual;

        public static Soldier Build(Transform parent)
        {
            var go = new GameObject("Soldier");
            go.transform.SetParent(parent, false);
            go.transform.localScale = Vector3.zero; // grows in on spawn (see Update)

            var visual = PrimitiveFactory.CreateSoldierVisual("Visual", ColorPalette.Soldier, go.transform);

            var s = go.AddComponent<Soldier>();
            s._visual = visual.transform;
            s._bobPhase = Random.Range(0f, Mathf.PI * 2f);
            return s;
        }

        public void SetTargetLocalPosition(Vector3 local)
        {
            _targetLocalPos = local;
        }

        /// <summary>Snaps position immediately (used when a soldier first spawns).</summary>
        public void SnapTo(Vector3 local)
        {
            _targetLocalPos = local;
            transform.localPosition = local;
        }

        /// <summary>Re-activates a pooled soldier so it grows in again.</summary>
        public void ResetForSpawn()
        {
            transform.localScale = Vector3.zero;
        }

        /// <summary>World position of the muzzle, used as a bullet origin.</summary>
        public Vector3 MuzzleWorldPosition => transform.position + Vector3.up * 0.45f + Vector3.forward * 0.3f;

        private void Update()
        {
            // Smoothly slide toward the assigned formation slot.
            transform.localPosition = Vector3.Lerp(transform.localPosition, _targetLocalPos, 10f * Time.deltaTime);

            // Grow-in pop on spawn.
            transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one, 12f * Time.deltaTime);

            // Run bob so the squad looks alive.
            _bobPhase += Time.deltaTime * 12f;
            if (_visual != null)
            {
                float bob = Mathf.Abs(Mathf.Sin(_bobPhase)) * 0.12f;
                var lp = _visual.localPosition;
                lp.y = bob;
                _visual.localPosition = lp;
            }
        }
    }
}
