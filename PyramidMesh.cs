using System.Collections.Generic;
using UnityEngine;

public class PyramidMesh : WireframeShape
{
    protected override void Build(List<Vector3> v, List<int[]> f)
    {
        v.AddRange(new Vector3[]
        {
            new(-1, -1, -1), new(1, -1, -1), // 0, 1  base
            new(1, -1, 1), new(-1, -1, 1),   // 2, 3  base
            new(0, 1, 0)                     // 4     apex
        });

        f.Add(new[] { 0, 1, 2, 3 }); // base
        f.Add(new[] { 0, 1, 4 });    // sides
        f.Add(new[] { 1, 2, 4 });
        f.Add(new[] { 2, 3, 4 });
        f.Add(new[] { 3, 0, 4 });
    }
}
