using System.Collections.Generic;
using UnityEngine;

namespace SoldierGame.Core
{
    /// <summary>
    /// Creates and caches flat, bright materials by colour so we don't allocate a
    /// new material per object. Uses an unlit shader for the clean hyper-casual look
    /// and cheap mobile rendering (no per-pixel lighting).
    /// </summary>
    public static class MaterialCache
    {
        private static readonly Dictionary<Color, Material> _cache = new Dictionary<Color, Material>();
        private static Shader _shader;

        private static Shader ResolveShader()
        {
            if (_shader != null) return _shader;
            // Prefer a cheap unlit shader; fall back to Standard if unavailable.
            _shader = Shader.Find("Unlit/Color");
            if (_shader == null) _shader = Shader.Find("Standard");
            if (_shader == null) _shader = Shader.Find("Sprites/Default");
            return _shader;
        }

        public static Material Get(Color color)
        {
            if (_cache.TryGetValue(color, out var mat) && mat != null)
                return mat;

            mat = new Material(ResolveShader()) { name = "Mat_" + color };
            mat.color = color;
            // If we ended up on Standard, keep it matte and slightly emissive so
            // colours stay vivid without heavy lighting.
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0.1f);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0f);
            _cache[color] = mat;
            return mat;
        }
    }
}
