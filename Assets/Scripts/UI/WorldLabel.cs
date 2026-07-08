using UnityEngine;
using SoldierGame.Core;

namespace SoldierGame.UI
{
    /// <summary>
    /// A reusable world-space text label built from a TextMesh (no font assets
    /// required). Used for gate values and barrel/enemy health numbers. Can face the
    /// camera (billboard) or hold a fixed rotation.
    /// </summary>
    public class WorldLabel : MonoBehaviour
    {
        private TextMesh _mesh;
        private bool _billboard;
        private Transform _cam;

        public static WorldLabel Create(Transform parent, float characterSize = 0.25f,
            bool billboard = true)
        {
            var go = new GameObject("WorldLabel");
            if (parent != null) go.transform.SetParent(parent, false);

            var mesh = go.AddComponent<TextMesh>();
            mesh.font = FontProvider.Default;
            var mr = go.GetComponent<MeshRenderer>();
            if (mr != null && mesh.font != null) mr.sharedMaterial = mesh.font.material;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.alignment = TextAlignment.Center;
            mesh.characterSize = characterSize;
            mesh.fontSize = 72;
            mesh.fontStyle = FontStyle.Bold;
            mesh.color = Color.white;

            var label = go.AddComponent<WorldLabel>();
            label._mesh = mesh;
            label._billboard = billboard;
            label._cam = Camera.main != null ? Camera.main.transform : null;
            return label;
        }

        public void SetText(string text) { if (_mesh != null) _mesh.text = text; }
        public void SetColor(Color c) { if (_mesh != null) _mesh.color = c; }

        private void LateUpdate()
        {
            if (!_billboard) return;
            if (_cam == null && Camera.main != null) _cam = Camera.main.transform;
            if (_cam != null)
                transform.rotation = Quaternion.LookRotation(transform.position - _cam.position);
        }
    }
}
