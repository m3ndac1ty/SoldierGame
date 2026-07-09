using UnityEngine;
using SoldierGame.Core;
using SoldierGame.Combat;
using SoldierGame.Squad;
using SoldierGame.UI;

namespace SoldierGame.Gates
{
    /// <summary>
    /// A floating panel the squad passes through to change its count. Colour and
    /// label communicate whether it helps (green) or hurts (red). Applies its
    /// operation exactly once, then plays a collection effect and disappears.
    /// </summary>
    public class Gate : MonoBehaviour
    {
        private GateType _type;
        private float _value;
        private bool _consumed;
        private WorldLabel _label;
        private Renderer _panelRenderer;

        public static Gate Build(Transform parent, GateType type, float value, float width = 3.0f)
        {
            var root = new GameObject($"Gate_{type}_{value}");
            if (parent != null) root.transform.SetParent(parent, false);

            var gate = root.AddComponent<Gate>();
            gate.Configure(type, value, width);
            return gate;
        }

        private void Configure(GateType type, float value, float width)
        {
            _type = type;
            _value = value;

            Color color = type.IsBeneficial(value) ? ColorPalette.GateGood : ColorPalette.GateBad;

            // Panel visual — emissive so it glows through the bloom.
            var panel = PrimitiveFactory.Create(PrimitiveType.Cube, "Panel", color, transform);
            panel.transform.localScale = new Vector3(width, 2.6f, 0.15f);
            panel.transform.localPosition = new Vector3(0f, 1.4f, 0f);
            _panelRenderer = panel.GetComponent<Renderer>();
            PrimitiveFactory.SetMaterial(panel, MaterialCache.GetEmissive(color, 1.6f), castShadows: false);

            // Posts on each side to frame the gate.
            for (int side = -1; side <= 1; side += 2)
            {
                var post = PrimitiveFactory.Create(PrimitiveType.Cube, "Post", Color.white, transform);
                post.transform.localScale = new Vector3(0.18f, 3.0f, 0.18f);
                post.transform.localPosition = new Vector3(side * width * 0.5f, 1.5f, 0f);
            }

            // Trigger volume spanning the panel; deep enough to catch the fast squad.
            var box = gameObject.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = new Vector3(0f, 1.4f, 0f);
            box.size = new Vector3(width, 2.6f, 1.2f);

            // Value label, facing back toward the incoming squad/camera.
            _label = WorldLabel.Create(transform, 0.4f, billboard: false);
            _label.transform.localPosition = new Vector3(0f, 1.4f, -0.2f);
            _label.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            _label.SetText(type.Label(value));
            _label.SetColor(Color.white);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_consumed) return;
            var squad = other.GetComponentInParent<SquadController>();
            if (squad == null) return;

            _consumed = true;
            squad.ApplyGate(_type, _value);

            // Feedback.
            Color color = _type.IsBeneficial(_value) ? ColorPalette.GateGood : ColorPalette.GateBad;
            EffectsManager.Instance?.SpawnFloatingText(_type.Label(_value), squad.HeadPosition(), color, 1.0f);
            AudioManager.Instance?.PlayGate();

            // Simple collection flash then hide.
            if (_panelRenderer != null)
                _panelRenderer.sharedMaterial = MaterialCache.Get(Color.white);

            gameObject.SetActive(false);
        }
    }
}
