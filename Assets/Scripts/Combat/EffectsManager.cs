using System.Collections;
using UnityEngine;
using SoldierGame.Core;

namespace SoldierGame.Combat
{
    /// <summary>
    /// Central "juice" service: hit sparks, explosions, floating numbers and camera
    /// shake. Kept in one place so any system can add feedback with a single call.
    /// </summary>
    public class EffectsManager : MonoBehaviour
    {
        public static EffectsManager Instance { get; private set; }

        private Transform _cameraTransform;
        private float _trauma;          // 0..1, decays over time
        private Vector3 _shakeOffset;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public void SetCamera(Transform cam) => _cameraTransform = cam;

        // ----- Floating numbers -------------------------------------------------

        public void SpawnFloatingText(string text, Vector3 position, Color color, float life = 0.8f)
        {
            FloatingText.Build().Show(text, position, color, life);
        }

        // ----- Hit sparks -------------------------------------------------------

        public void SpawnHit(Vector3 position)
        {
            var spark = PrimitiveFactory.Create(PrimitiveType.Sphere, "Hit", ColorPalette.Bullet);
            spark.transform.position = position;
            spark.transform.localScale = Vector3.one * 0.3f;
            StartCoroutine(PunchAndKill(spark.transform, 0.12f, 0.6f));
        }

        // ----- Explosions -------------------------------------------------------

        public void SpawnExplosion(Vector3 position, float size = 1.5f, float trauma = 0.35f)
        {
            var boom = PrimitiveFactory.Create(PrimitiveType.Sphere, "Explosion", ColorPalette.Explosion);
            boom.transform.position = position;
            boom.transform.localScale = Vector3.one * 0.2f;
            StartCoroutine(ExpandAndKill(boom.transform, size, 0.3f));
            AddTrauma(trauma);
            AudioManager.Instance?.PlayExplosion();
        }

        private IEnumerator ExpandAndKill(Transform t, float targetScale, float duration)
        {
            float e = 0f;
            while (e < duration && t != null)
            {
                e += Time.deltaTime;
                float k = e / duration;
                t.localScale = Vector3.one * Mathf.Lerp(0.2f, targetScale, k);
                yield return null;
            }
            if (t != null) Destroy(t.gameObject);
        }

        private IEnumerator PunchAndKill(Transform t, float grow, float duration)
        {
            float e = 0f;
            Vector3 start = t.localScale;
            Vector3 peak = start + Vector3.one * grow;
            while (e < duration && t != null)
            {
                e += Time.deltaTime;
                float k = e / duration;
                t.localScale = Vector3.Lerp(peak, Vector3.zero, k);
                yield return null;
            }
            if (t != null) Destroy(t.gameObject);
        }

        // ----- Screen shake -----------------------------------------------------

        public void AddTrauma(float amount)
        {
            _trauma = Mathf.Clamp01(_trauma + amount);
        }

        private void LateUpdate()
        {
            if (_cameraTransform == null) return;

            // Remove last frame's offset, compute a new one from remaining trauma.
            _cameraTransform.localPosition -= _shakeOffset;

            if (_trauma > 0f)
            {
                float shake = _trauma * _trauma; // quadratic falloff feels nicer
                float mag = 0.35f * shake;
                _shakeOffset = new Vector3(
                    Random.Range(-1f, 1f) * mag,
                    Random.Range(-1f, 1f) * mag,
                    0f);
                _cameraTransform.localPosition += _shakeOffset;
                _trauma = Mathf.Max(0f, _trauma - Time.deltaTime * 1.5f);
            }
            else
            {
                _shakeOffset = Vector3.zero;
            }
        }
    }
}
