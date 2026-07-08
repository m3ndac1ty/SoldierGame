using UnityEngine;

namespace SoldierGame.Core
{
    /// <summary>
    /// Bright, low-poly-friendly colour palette used across the prototype so the
    /// look stays consistent. Centralising these makes a future art pass trivial.
    /// </summary>
    public static class ColorPalette
    {
        public static readonly Color Sky        = new Color(0.53f, 0.81f, 0.98f);
        public static readonly Color Road        = new Color(0.32f, 0.34f, 0.40f);
        public static readonly Color RoadStripe  = new Color(0.95f, 0.85f, 0.30f);
        public static readonly Color Grass        = new Color(0.40f, 0.72f, 0.36f);
        public static readonly Color Water        = new Color(0.20f, 0.55f, 0.85f);

        public static readonly Color Soldier      = new Color(0.20f, 0.60f, 1.00f);
        public static readonly Color Bullet       = new Color(1.00f, 0.85f, 0.20f);

        public static readonly Color GateGood     = new Color(0.30f, 0.85f, 0.40f);
        public static readonly Color GateBad      = new Color(0.90f, 0.30f, 0.30f);

        public static readonly Color Barrel       = new Color(0.85f, 0.55f, 0.20f);
        public static readonly Color Enemy        = new Color(0.75f, 0.25f, 0.55f);
        public static readonly Color Boss         = new Color(0.55f, 0.15f, 0.65f);

        public static readonly Color Explosion    = new Color(1.00f, 0.55f, 0.10f);

        /// <summary>Returns a colour interpolated from bad(0) to good(1).</summary>
        public static Color GoodBad(float t)
        {
            return Color.Lerp(GateBad, GateGood, Mathf.Clamp01(t));
        }
    }
}
