using System.Collections.Generic;
using UnityEngine;

namespace SoldierGame.Squad
{
    /// <summary>
    /// Computes local formation positions for a given number of soldiers. Produces a
    /// centred grid that grows wider/deeper as the squad grows, staying within a
    /// maximum width so the group never spills off the road.
    /// </summary>
    public static class FormationManager
    {
        /// <summary>
        /// Fills <paramref name="results"/> with one local position per soldier.
        /// </summary>
        /// <param name="count">Number of visual soldiers to place.</param>
        /// <param name="spacing">Distance between soldiers.</param>
        /// <param name="maxWidth">Maximum half-extent width the formation may occupy.</param>
        public static void GetPositions(int count, float spacing, float maxWidth, List<Vector3> results)
        {
            results.Clear();
            if (count <= 0) return;

            // Columns are limited so a big squad grows backwards, not off the road.
            int maxColumns = Mathf.Max(1, Mathf.FloorToInt((maxWidth * 2f) / spacing) + 1);
            int columns = Mathf.Min(count, maxColumns);
            columns = Mathf.Max(1, columns);

            float rowWidth = (columns - 1) * spacing;
            float startX = -rowWidth * 0.5f;

            for (int i = 0; i < count; i++)
            {
                int col = i % columns;
                int row = i / columns;

                float x = startX + col * spacing;
                // Rows extend behind the leading edge.
                float z = -row * spacing;

                // Slight stagger on alternate rows to avoid perfect grid rigidity.
                if (row % 2 == 1) x += spacing * 0.5f;

                results.Add(new Vector3(x, 0f, z));
            }
        }
    }
}
