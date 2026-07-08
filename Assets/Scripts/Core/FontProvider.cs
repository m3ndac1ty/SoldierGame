using UnityEngine;

namespace SoldierGame.Core
{
    /// <summary>
    /// Resolves a usable built-in font once and caches it, so world-space TextMesh
    /// labels and UI Text render without any imported font assets.
    /// </summary>
    public static class FontProvider
    {
        private static Font _font;

        public static Font Default
        {
            get
            {
                if (_font != null) return _font;
                try { _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch { }
                if (_font == null) { try { _font = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch { } }
                if (_font == null) _font = Font.CreateDynamicFontFromOSFont("Arial", 16);
                return _font;
            }
        }
    }
}
