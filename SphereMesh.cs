using System.Collections.Generic;
using UnityEngine;

public class SphereMesh : WireframeShape
{
    [Min(6)] [SerializeField] private int segments = 12; // slices around the Y axis (more than 5)
    [Min(3)] [SerializeField] private int rings = 8;     // slices from pole to pole

    protected override void Build(List<Vector3> v, List<int[]> f)
    {
        segments = Mathf.Max(6, segments);
        rings = Mathf.Max(3, rings);

        // 0 = top pole
        v.Add(new Vector3(0, 1, 0));

        // middle rings
        for (int r = 1; r < rings; r++)
        {
            float phi = Mathf.PI * r / rings; // 0..PI
            float y = Mathf.Cos(phi);
            float radius = Mathf.Sin(phi);

            for (int s = 0; s < segments; s++)
            {
                float theta = 2f * Mathf.PI * s / segments;
                v.Add(new Vector3(radius * Mathf.Cos(theta), y, radius * Mathf.Sin(theta)));
            }
        }

        // last = bottom pole
        v.Add(new Vector3(0, -1, 0));
        int bottom = v.Count - 1;

        int Idx(int ring, int seg) => 1 + (ring - 1) * segments + (seg % segments);

        // top cap (triangles)
        for (int s = 0; s < segments; s++)
            f.Add(new[] { 0, Idx(1, s), Idx(1, s + 1) });

        // body (quads)
        for (int r = 1; r < rings - 1; r++)
        {
            for (int s = 0; s < segments; s++)
            {
                f.Add(new[] { Idx(r, s), Idx(r + 1, s), Idx(r + 1, s + 1), Idx(r, s + 1) });
            }
        }

        // bottom cap (triangles)
        for (int s = 0; s < segments; s++)
            f.Add(new[] { Idx(rings - 1, s), bottom, Idx(rings - 1, s + 1) });
    }
}
