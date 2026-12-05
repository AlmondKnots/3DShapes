using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Base class: handles rotation (X and Y), perspective projection,
/// back-face culling and drawing the edges as lines.
/// Subclasses only describe their vertices and faces.
/// </summary>
public abstract class WireframeShape : MonoBehaviour
{
    [SerializeField] private Material lineMat;
    [SerializeField] private Vector3 position = Vector3.zero;
    [SerializeField] private float scale = 1;

    [Header("Rotation (degrees)")]
    [SerializeField] private float xRotation = 0;
    [SerializeField] private float yRotation = 0;
    [SerializeField] private bool autoRotate = true;
    [SerializeField] private float xSpeed = 30f;
    [SerializeField] private float ySpeed = 45f;

    [Range(1, 500)] [SerializeField] private float focalLength = 20f;

    private readonly List<Vector3> verts = new();
    private readonly List<int[]> faces = new();
    private readonly List<Vector3> rotated = new();
    private readonly List<Vector3> projected = new();
    private readonly List<int> visibleEdges = new();
    private readonly HashSet<long> seenEdges = new();
    private Mesh mesh;

    /// <summary>Fill in the vertices and the faces (indices into verts).</summary>
    protected abstract void Build(List<Vector3> v, List<int[]> f);

    private void Awake()
    {
        Build(verts, faces);
        mesh = new Mesh();
        gameObject.AddComponent<MeshFilter>().mesh = mesh;
        gameObject.AddComponent<MeshRenderer>().material = lineMat;
    }

    private void LateUpdate()
    {
        if (autoRotate)
        {
            xRotation = (xRotation + xSpeed * Time.deltaTime) % 360f;
            yRotation = (yRotation + ySpeed * Time.deltaTime) % 360f;
        }

        rotated.Clear();
        projected.Clear();
        foreach (var point in verts)
        {
            var r = Rotate(point);
            rotated.Add(r);
            projected.Add(Project(r));
        }

        mesh.vertices = projected.ToArray();
        visibleEdges.Clear();
        seenEdges.Clear();

        foreach (var f in faces)
        {
            if (!FaceIsVisible(f)) continue;

            for (int i = 0; i < f.Length; i++)
            {
                int a = f[i];
                int b = f[(i + 1) % f.Length];
                long key = a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
                if (!seenEdges.Add(key)) continue; // skip shared edges already added

                visibleEdges.Add(a);
                visibleEdges.Add(b);
            }
        }

        mesh.SetIndices(visibleEdges, MeshTopology.Lines, 0);
        mesh.RecalculateBounds();
    }

    #region Helpers

    private Vector3 Rotate(Vector3 point)
    {
        point *= .5f;

        float cx = Mathf.Cos(xRotation * Mathf.Deg2Rad), sx = Mathf.Sin(xRotation * Mathf.Deg2Rad);
        float cy = Mathf.Cos(yRotation * Mathf.Deg2Rad), sy = Mathf.Sin(yRotation * Mathf.Deg2Rad);

        // rotate via X axis
        float y1 = point.y * cx - point.z * sx;
        float z1 = point.y * sx + point.z * cx;

        // rotate via Y axis
        float x2 = point.x * cy - z1 * sy;
        float z2 = point.x * sy + z1 * cy;

        return new Vector3(x2 + position.x, y1 + position.y, z2 + position.z);
    }

    private Vector2 Project(Vector3 p)
    {
        float persp = focalLength / (focalLength + p.z);
        return new Vector2(p.x, p.y) * scale * persp;
    }

    /// <summary>
    /// Winding-independent back-face test. The normal is flipped so it points
    /// away from the shape's centre, then compared with the view direction
    /// (camera sits at z = -focalLength in this projection).
    /// </summary>
    private bool FaceIsVisible(int[] f)
    {
        Vector3 a = rotated[f[0]], b = rotated[f[1]], c = rotated[f[2]];
        Vector3 normal = Vector3.Cross(b - a, c - a);

        Vector3 centre = Vector3.zero;
        foreach (var i in f) centre += rotated[i];
        centre /= f.Length;

        if (Vector3.Dot(normal, centre - position) < 0) normal = -normal;

        Vector3 camera = new Vector3(0, 0, -focalLength);
        return Vector3.Dot(normal, centre - camera) < 0;
    }

    #endregion
}
