using UnityEngine;

namespace SoldierGame.Core
{
    /// <summary>
    /// Helpers for spawning coloured primitive meshes. All prototype visuals are
    /// built from these so the game runs with zero imported art. Swapping in real
    /// models later means replacing these calls with prefab instantiation.
    /// </summary>
    public static class PrimitiveFactory
    {
        public static GameObject Create(PrimitiveType type, string name, Color color,
            Transform parent = null, bool withCollider = false)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;

            // Strip the default collider unless explicitly requested — most visuals
            // are decorative and we manage physics deliberately.
            var col = go.GetComponent<Collider>();
            if (col != null)
            {
                if (withCollider) col.isTrigger = true;
                else Object.Destroy(col);
            }

            var rend = go.GetComponent<Renderer>();
            if (rend != null)
            {
                rend.sharedMaterial = MaterialCache.Get(color);
                rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                rend.receiveShadows = false;
            }

            if (parent != null) go.transform.SetParent(parent, false);
            return go;
        }

        /// <summary>Creates a simple capsule "soldier" body as a child transform.</summary>
        public static GameObject CreateSoldierVisual(string name, Color color, Transform parent)
        {
            var root = new GameObject(name);
            if (parent != null) root.transform.SetParent(parent, false);

            var body = Create(PrimitiveType.Capsule, "Body", color, root.transform);
            body.transform.localScale = new Vector3(0.35f, 0.4f, 0.35f);
            body.transform.localPosition = new Vector3(0f, 0.4f, 0f);

            // A tiny gun barrel so the auto-shooting reads clearly.
            var gun = Create(PrimitiveType.Cube, "Gun", Color.gray, root.transform);
            gun.transform.localScale = new Vector3(0.08f, 0.08f, 0.35f);
            gun.transform.localPosition = new Vector3(0.12f, 0.45f, 0.25f);

            return root;
        }
    }
}
