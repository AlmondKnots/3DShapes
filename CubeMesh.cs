using System.Collections.Generic;
using UnityEngine;

public class CubeMesh : WireframeShape
{
    protected override void Build(List<Vector3> v, List<int[]> f)
    {
        v.AddRange(new Vector3[]
        {
            new(-1, -1, -1), new(1, -1, -1), new(1, 1, -1), new(-1, 1, -1),
            new(-1, -1, 1), new(1, -1, 1), new(1, 1, 1), new(-1, 1, 1)
        });

        f.Add(new[] { 0, 1, 2, 3 });
        f.Add(new[] { 5, 4, 7, 6 });
        f.Add(new[] { 4, 0, 3, 7 });
        f.Add(new[] { 1, 5, 6, 2 });
        f.Add(new[] { 3, 2, 6, 7 });
        f.Add(new[] { 0, 4, 5, 1 });
    }
}
