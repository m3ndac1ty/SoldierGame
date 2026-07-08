using UnityEngine;

namespace SoldierGame.Gates
{
    /// <summary>The arithmetic a gate applies to the squad count.</summary>
    public enum GateType
    {
        Add,       // count + value
        Subtract,  // count - value
        Multiply,  // count * value
        Divide     // count / value  (floored, never below zero)
    }

    public static class GateTypeExtensions
    {
        /// <summary>Applies the operation to a squad count, clamped at zero.</summary>
        public static int Apply(this GateType type, int current, float value)
        {
            float result;
            switch (type)
            {
                case GateType.Add:      result = current + value; break;
                case GateType.Subtract: result = current - value; break;
                case GateType.Multiply: result = current * value; break;
                case GateType.Divide:   result = value != 0f ? current / value : current; break;
                default:                result = current; break;
            }
            return Mathf.Max(0, Mathf.FloorToInt(result));
        }

        /// <summary>Human-readable label such as "+15", "x2", "÷3".</summary>
        public static string Label(this GateType type, float value)
        {
            switch (type)
            {
                case GateType.Add:      return "+" + Mathf.RoundToInt(value);
                case GateType.Subtract: return "-" + Mathf.RoundToInt(value);
                case GateType.Multiply: return "x" + Trim(value);
                case GateType.Divide:   return "÷" + Trim(value);
                default:                return "?";
            }
        }

        /// <summary>True if the operation generally helps the player.</summary>
        public static bool IsBeneficial(this GateType type, float value)
        {
            switch (type)
            {
                case GateType.Add:      return value > 0f;
                case GateType.Multiply: return value > 1f;
                case GateType.Subtract: return false;
                case GateType.Divide:   return false;
                default:                return true;
            }
        }

        private static string Trim(float v)
        {
            return Mathf.Approximately(v, Mathf.Round(v))
                ? Mathf.RoundToInt(v).ToString()
                : v.ToString("0.0");
        }
    }
}
