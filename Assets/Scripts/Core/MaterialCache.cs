using System.Collections.Generic;
using UnityEngine;

namespace SoldierGame.Core
{
    /// <summary>
    /// Creates and caches materials for the glossy, vibrant look. Standard (lit)
    /// materials so surfaces catch the key light and soft shadows; an emissive
    /// variant pushes colour above 1.0 so the camera's bloom makes gates, bullets,
    /// coins and explosions glow. Materials are cached by key to avoid per-object
    /// allocations (draws still batch by shared material).
    /// </summary>
    public static class MaterialCache
    {
        private struct Key
        {
            public Color color;
            public float emission;   // 0 = matte, >0 = emissive multiplier
            public float smoothness;
        }

        private static readonly Dictionary<Key, Material> _cache = new Dictionary<Key, Material>();
        private static Shader _standard;
        private static Shader _unlit;

        private static Shader Standard
        {
            get
            {
                if (_standard == null) _standard = Shader.Find("Standard");
                if (_standard == null) _standard = Shader.Find("Unlit/Color");
                return _standard;
            }
        }

        private static Shader Unlit
        {
            get
            {
                if (_unlit == null) _unlit = Shader.Find("Unlit/Color");
                if (_unlit == null) _unlit = Shader.Find("Standard");
                return _unlit;
            }
        }

        /// <summary>Matte, lit material of the given colour.</summary>
        public static Material Get(Color color) => Build(color, 0f, 0.25f);

        /// <summary>Slightly glossy lit material.</summary>
        public static Material GetGlossy(Color color, float smoothness = 0.5f) => Build(color, 0f, smoothness);

        /// <summary>Emissive material that blooms. emissionMul &gt; 1 recommended.</summary>
        public static Material GetEmissive(Color color, float emissionMul = 2.2f) => Build(color, emissionMul, 0.2f);

        /// <summary>Cheap unlit material (used for particles/effects that shouldn't be shaded).</summary>
        public static Material GetUnlit(Color color)
        {
            var key = new Key { color = color, emission = -1f, smoothness = 0f };
            if (_cache.TryGetValue(key, out var m) && m != null) return m;
            m = new Material(Unlit) { name = "Unlit_" + color };
            m.color = color;
            _cache[key] = m;
            return m;
        }

        private static Material Build(Color color, float emission, float smoothness)
        {
            var key = new Key { color = color, emission = emission, smoothness = smoothness };
            if (_cache.TryGetValue(key, out var mat) && mat != null) return mat;

            mat = new Material(Standard) { name = $"Mat_{color}_{emission}" };
            mat.color = color;

            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0f);

            if (emission > 0f && mat.HasProperty("_EmissionColor"))
            {
                mat.EnableKeyword("_EMISSION");
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
                // HDR emission (>1) so the bloom pass picks it up.
                mat.SetColor("_EmissionColor", color * emission);
            }

            _cache[key] = mat;
            return mat;
        }
    }
}
