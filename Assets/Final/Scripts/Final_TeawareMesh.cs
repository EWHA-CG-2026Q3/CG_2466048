using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_TeawareMesh : MonoBehaviour
{
    public enum Kind { Cup, Jar }

    public Kind kind = Kind.Cup;
    [Range(6, 48)] public int n = 20;
    public float radius = 0.09f;
    public float height = 0.16f;

    Mesh mesh;
    readonly List<Vector3> v = new List<Vector3>();

    void OnEnable() { Build(); }
    void OnValidate() { if (isActiveAndEnabled) Build(); }

    public void Build()
    {
        if (mesh == null) mesh = new Mesh { name = "Final_Teaware", hideFlags = HideFlags.DontSave };
        mesh.Clear();
        v.Clear();

        var body = new List<int>();
        var inside = new List<int>();

        if (kind == Kind.Cup)
        {
            Revolve(body, P(0, 0), P(1.25f, 0));
            Revolve(body, P(1.25f, 0), P(1.6f, 0.12f));
            Revolve(body, P(1.6f, 0.12f), P(1.45f, 0.12f), P(0, 0.09f));
            Revolve(body, P(0.6f, 0.09f), P(0.6f, 0.19f));
            Revolve(body, Curve(P(0.6f, 0.19f), P(1.05f, 0.25f), P(1.05f, 0.65f), P(1.0f, 1.0f)));
            Revolve(body, P(1.0f, 1.0f), P(0.86f, 1.0f));
            Revolve(body, Curve(P(0.86f, 1.0f), P(0.9f, 0.62f), P(0.85f, 0.35f), P(0, 0.3f)));
            Revolve(inside, P(0.88f, 0.82f), P(0, 0.82f));
        }
        else
        {
            Revolve(body, P(0, 0), P(0.65f, 0));
            Revolve(body, Curve(P(0.65f, 0), P(1.25f, 0.2f), P(1.15f, 0.7f), P(0.55f, 0.8f)));
            Revolve(body, P(0.55f, 0.8f), P(0.55f, 0.86f));
            Revolve(body, P(0.55f, 0.86f), P(0.72f, 0.86f));
            Revolve(body, Curve(P(0.72f, 0.86f), P(0.65f, 0.95f), P(0.35f, 0.98f), P(0.15f, 0.98f)));
            Revolve(inside, Curve(P(0.15f, 0.98f), P(0.3f, 1.05f), P(0.2f, 1.12f), P(0, 1.12f)));
        }

        mesh.SetVertices(v);
        mesh.subMeshCount = 2;
        mesh.SetTriangles(body, 0);
        mesh.SetTriangles(inside, 1);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    Vector2 P(float r, float y) => new Vector2(r * radius, y * height);

    static Vector2[] Curve(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3)
    {
        const int steps = 8;
        var pts = new Vector2[steps + 1];
        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;
            Vector2 a = Vector2.Lerp(p0, p1, t), b = Vector2.Lerp(p1, p2, t), c = Vector2.Lerp(p2, p3, t);
            Vector2 d = Vector2.Lerp(a, b, t), e = Vector2.Lerp(b, c, t);
            pts[i] = Vector2.Lerp(d, e, t);
        }
        return pts;
    }

    void Revolve(List<int> tri, params Vector2[] line)
    {
        int start = v.Count, m = line.Length;
        for (int i = 0; i <= n; i++)
        {
            float a = 2f * Mathf.PI * i / n;
            for (int j = 0; j < m; j++)
                v.Add(new Vector3(Mathf.Cos(a) * line[j].x, line[j].y, Mathf.Sin(a) * line[j].x));
        }
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m - 1; j++)
            {
                int a = start + i * m + j, b = a + 1, c = a + m, d = c + 1;
                tri.Add(a); tri.Add(b); tri.Add(c);
                tri.Add(b); tri.Add(d); tri.Add(c);
            }
    }
}
