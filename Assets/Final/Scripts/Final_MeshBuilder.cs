using System.Collections.Generic;
using UnityEngine;

public class Final_MeshBuilder
{
    public readonly List<Vector3> v = new List<Vector3>();
    public readonly List<Vector3> nor = new List<Vector3>();
    public readonly List<Vector2> uv = new List<Vector2>();
    readonly List<int>[] sub;

    public Final_MeshBuilder(int subMeshes)
    {
        sub = new List<int>[subMeshes];
        for (int i = 0; i < subMeshes; i++) sub[i] = new List<int>();
    }

    public int Add(Vector3 p, Vector3 normal, Vector2 t)
    {
        v.Add(p); nor.Add(normal); uv.Add(t);
        return v.Count - 1;
    }

    public void Tri(int s, int a, int b, int c)
    {
        Vector3 face = Vector3.Cross(v[b] - v[a], v[c] - v[a]);
        if (Vector3.Dot(face, nor[a] + nor[b] + nor[c]) < 0f) { int tmp = b; b = c; c = tmp; }
        sub[s].Add(a); sub[s].Add(b); sub[s].Add(c);
    }

    public void Tube(int s, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float r0, float r1, int segments, int sides)
    {
        Vector3 side = Vector3.right;
        int start = v.Count;
        for (int i = 0; i <= segments; i++)
        {
            float t = (float)i / segments;
            Vector3 c = Final_Spline.Bezier(p0, p1, p2, p3, t);
            Vector3 ahead = Final_Spline.Bezier(p0, p1, p2, p3, Mathf.Min(1f, t + 0.02f));
            Vector3 back = Final_Spline.Bezier(p0, p1, p2, p3, Mathf.Max(0f, t - 0.02f));
            Vector3 tangent = (ahead - back).normalized;
            side = Vector3.ProjectOnPlane(side, tangent);
            if (side.sqrMagnitude < 1e-4f) side = Vector3.ProjectOnPlane(Vector3.forward, tangent);
            side.Normalize();
            Vector3 up = Vector3.Cross(tangent, side);
            float r = Mathf.Lerp(r0, r1, t);
            for (int k = 0; k <= sides; k++)
            {
                float a = 2f * Mathf.PI * k / sides;
                Vector3 n = side * Mathf.Cos(a) + up * Mathf.Sin(a);
                Add(c + n * r, n, new Vector2((float)k / sides, t * 3f));
            }
        }
        for (int i = 0; i < segments; i++)
            for (int k = 0; k < sides; k++)
            {
                int a = start + i * (sides + 1) + k, b = a + sides + 1;
                Tri(s, a, b, a + 1);
                Tri(s, a + 1, b, b + 1);
            }
    }

    public void Apply(Mesh mesh)
    {
        mesh.Clear();
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.SetVertices(v);
        mesh.SetNormals(nor);
        mesh.SetUVs(0, uv);
        mesh.subMeshCount = sub.Length;
        for (int i = 0; i < sub.Length; i++) mesh.SetTriangles(sub[i], i);
        mesh.RecalculateBounds();
    }
}
