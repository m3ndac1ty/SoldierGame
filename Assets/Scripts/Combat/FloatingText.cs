using UnityEngine;
using SoldierGame.Core;

namespace SoldierGame.Combat
{
    /// <summary>
    /// A short-lived world-space number that floats up and fades — used for damage
    /// numbers and squad +/- popups. Built from a TextMesh so it needs no fonts.
    /// </summary>
    public class FloatingText : MonoBehaviour
    {
        private TextMesh _mesh;
        private float _life;
        private float _age;
        private Vector3 _velocity;
        private Color _baseColor;
        private Transform _cam;

        public static FloatingText Build()
        {
            var go = new GameObject("FloatingText");
            var mesh = go.AddComponent<TextMesh>();
            mesh.font = FontProvider.Default;
            var mr = go.GetComponent<MeshRenderer>();
            if (mr != null && mesh.font != null) mr.sharedMaterial = mesh.font.material;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.alignment = TextAlignment.Center;
            mesh.characterSize = 0.18f;
            mesh.fontSize = 64;
            mesh.fontStyle = FontStyle.Bold;
            mesh.color = Color.white;

            var ft = go.AddComponent<FloatingText>();
            ft._mesh = mesh;
            return ft;
        }

        public void Show(string text, Vector3 position, Color color, float life = 0.8f)
        {
            transform.position = position;
            _mesh.text = text;
            _baseColor = color;
            _mesh.color = color;
            _life = life;
            _age = 0f;
            _velocity = new Vector3(Random.Range(-0.4f, 0.4f), 2.2f, 0f);
            _cam = Camera.main != null ? Camera.main.transform : null;
        }

        private void Update()
        {
            _age += Time.deltaTime;
            transform.position += _velocity * Time.deltaTime;
            _velocity.y -= 2.5f * Time.deltaTime;

            // Billboard toward the camera so text is always readable.
            if (_cam != null)
                transform.rotation = Quaternion.LookRotation(transform.position - _cam.position);

            float t = _age / _life;
            var c = _baseColor;
            c.a = Mathf.Clamp01(1f - t);
            _mesh.color = c;

            if (_age >= _life)
                Destroy(gameObject);
        }
    }
}
