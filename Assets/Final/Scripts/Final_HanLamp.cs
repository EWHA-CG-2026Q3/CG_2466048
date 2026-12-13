using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_HanLamp : MonoBehaviour
{
    [Range(4, 24)] public int n = 8;
    public float postHeight = 3.3f;
    public float armLength = 0.6f;
    public float lanternHeight = 0.55f;

    const int Stone = 0, Wood = 1, Paper = 2, Roof = 3;

    Mesh mesh;
    List<Vector3> v;
    List<int>[] tri;

    void OnEnable() { Build(); }
    void OnValidate() { if (isActiveAndEnabled) Build(); }

    public Vector3 LanternCenter { get { return new Vector3(armLength, postHeight - 0.55f, 0f); } }

    public void Build()
    {
        if (mesh == null) mesh = new Mesh { name = "Final_HanLamp", hideFlags = HideFlags.DontSave };
        mesh.Clear();
        v = new List<Vector3>();
        tri = new List<int>[4];
        for (int i = 0; i < tri.Length; i++) tri[i] = new List<int>();

        Prism(Stone, 0f, 0.16f, 0.3f, 0.26f);
        Prism(Stone, 0.16f, 0.32f, 0.2f, 0.16f);
        Prism(Wood, 0.32f, postHeight, 0.085f, 0.065f);
        Prism(Wood, postHeight, postHeight + 0.12f, 0.11f, 0.02f);

        Arm();
        Lantern(LanternCenter);

        mesh.SetVertices(v);
        mesh.subMeshCount = tri.Length;
        for (int i = 0; i < tri.Length; i++) mesh.SetTriangles(tri[i], i);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    static Vector3 DeCasteljau(float t, params Vector3[] p)
    {
        var q = (Vector3[])p.Clone();
        for (int count = q.Length - 1; count > 0; count--)
            for (int i = 0; i < count; i++)
                q[i] = Vector3.Lerp(q[i], q[i + 1], t);
        return q[0];
    }

    void Patch(int s, Vector3 p00, Vector3 p10, Vector3 p01, Vector3 p11)
    {
        int b = v.Count;
        v.Add(p00); v.Add(p10); v.Add(p01); v.Add(p11);
        tri[s].Add(b);     tri[s].Add(b + 2); tri[s].Add(b + 1);
        tri[s].Add(b + 1); tri[s].Add(b + 2); tri[s].Add(b + 3);
    }

    void Prism(int s, float y0, float y1, float r0, float r1)
    {
        var bottom = new Vector3(0, y0, 0);
        var top = new Vector3(0, y1, 0);
        for (int i = 0; i < n; i++)
        {
            float a0 = 2f * Mathf.PI * i / n, a1 = 2f * Mathf.PI * (i + 1) / n;
            var d0 = new Vector3(Mathf.Cos(a0), 0, Mathf.Sin(a0));
            var d1 = new Vector3(Mathf.Cos(a1), 0, Mathf.Sin(a1));
            Patch(s, bottom + d0 * r0, bottom + d1 * r0, top + d0 * r1, top + d1 * r1);
            Patch(s, top + d0 * r1, top + d1 * r1, top, top);
            Patch(s, bottom + d1 * r0, bottom + d0 * r0, bottom, bottom);
        }
    }

    void Box(int s, Vector3 c, Vector3 size)
    {
        Vector3 h = size * 0.5f;
        Vector3 x = new Vector3(h.x, 0, 0), y = new Vector3(0, h.y, 0), z = new Vector3(0, 0, h.z);
        Face(s, c - z, x, y);
        Face(s, c + z, -x, y);
        Face(s, c + x, z, y);
        Face(s, c - x, -z, y);
        Face(s, c + y, x, z);
        Face(s, c - y, x, -z);
    }

    void Face(int s, Vector3 c, Vector3 right, Vector3 up)
    {
        Patch(s, c - right - up, c + right - up, c - right + up, c + right + up);
    }

    void Arm()
    {
        var p0 = new Vector3(0f, postHeight - 0.25f, 0f);
        var p1 = new Vector3(armLength * 0.1f, postHeight + 0.3f, 0f);
        var p2 = new Vector3(armLength * 0.7f, postHeight + 0.3f, 0f);
        var p3 = new Vector3(armLength, postHeight - 0.02f, 0f);

        const int steps = 16;
        const float w = 0.035f;
        var point = new Vector3[steps + 1];
        var up = new Vector3[steps + 1];
        for (int i = 0; i <= steps; i++)
            point[i] = DeCasteljau((float)i / steps, p0, p1, p2, p3);
        for (int i = 0; i <= steps; i++)
        {
            Vector3 d = (point[Mathf.Min(i + 1, steps)] - point[Mathf.Max(i - 1, 0)]).normalized;
            up[i] = new Vector3(-d.y, d.x, 0f) * w;
        }

        var side = new Vector3(0f, 0f, w);
        for (int i = 0; i < steps; i++)
        {
            Vector3 a = point[i], b = point[i + 1];
            Vector3 au = up[i], bu = up[i + 1];
            Patch(Wood, a - au - side, b - bu - side, a + au - side, b + bu - side);
            Patch(Wood, b - bu + side, a - au + side, b + bu + side, a + au + side);
            Patch(Wood, a + au - side, b + bu - side, a + au + side, b + bu + side);
            Patch(Wood, a - au + side, b - bu + side, a - au - side, b - bu - side);
        }
        Box(Wood, new Vector3(armLength, postHeight - 0.09f, 0f), new Vector3(0.025f, 0.16f, 0.025f));
    }

    void Lantern(Vector3 c)
    {
        float w = 0.4f, h = lanternHeight;
        Box(Paper, c, new Vector3(w, h, w));

        float t = 0.045f, half = w * 0.5f;
        for (int ix = -1; ix <= 1; ix += 2)
            for (int iz = -1; iz <= 1; iz += 2)
                Box(Wood, c + new Vector3(ix * half, 0, iz * half), new Vector3(t, h + 0.06f, t));

        for (int iy = -1; iy <= 1; iy += 2)
        {
            float y = iy * h * 0.5f;
            for (int i = -1; i <= 1; i += 2)
            {
                Box(Wood, c + new Vector3(0, y, i * half), new Vector3(w + t, t, t));
                Box(Wood, c + new Vector3(i * half, y, 0), new Vector3(t, t, w + t));
            }
        }

        float bar = 0.016f;
        for (int i = -1; i <= 1; i += 2)
        {
            for (int k = -1; k <= 1; k += 2)
            {
                Box(Wood, c + new Vector3(k * w / 6f, 0, i * (half + 0.004f)), new Vector3(bar, h, bar));
                Box(Wood, c + new Vector3(i * (half + 0.004f), 0, k * w / 6f), new Vector3(bar, h, bar));
            }
            Box(Wood, c + new Vector3(0, 0, i * (half + 0.004f)), new Vector3(w, bar, bar));
            Box(Wood, c + new Vector3(i * (half + 0.004f), 0, 0), new Vector3(bar, bar, w));
        }

        Box(Wood, c - Vector3.up * (h * 0.5f + 0.06f), new Vector3(0.14f, 0.07f, 0.14f));
        RoofTiles(c + Vector3.up * (h * 0.5f + 0.03f));
    }

    void RoofTiles(Vector3 c)
    {
        const int cols = 10;
        float eave = 0.42f, ridge = 0.07f, height = 0.24f, lift = 0.11f;
        var corner = new Vector3[] { new Vector3(-1, 0, -1), new Vector3(1, 0, -1), new Vector3(1, 0, 1), new Vector3(-1, 0, 1) };

        for (int side = 0; side < 4; side++)
        {
            Vector3 a = corner[side], b = corner[(side + 1) % 4];
            Vector3 e0 = c + a * eave + Vector3.up * lift;
            Vector3 e2 = c + b * eave + Vector3.up * lift;
            Vector3 e1 = c + (a + b) * 0.5f * eave * 0.92f - Vector3.up * lift * 0.7f;
            Vector3 r0 = c + a * ridge + Vector3.up * height;
            Vector3 r1 = c + b * ridge + Vector3.up * height;

            for (int i = 0; i < cols; i++)
            {
                float u0 = (float)i / cols, u1 = (float)(i + 1) / cols;
                Vector3 q0 = DeCasteljau(u0, e0, e1, e2), q1 = DeCasteljau(u1, e0, e1, e2);
                Vector3 s0 = Vector3.Lerp(r0, r1, u0), s1 = Vector3.Lerp(r0, r1, u1);
                Patch(Roof, q0, q1, s0, s1);
                Patch(Roof, q1, q0, s1, s0);
                Patch(Roof, q0 - Vector3.up * 0.035f, q1 - Vector3.up * 0.035f, q0, q1);
            }
            Vector3 lip = Vector3.up * 0.04f;
            Patch(Roof, e0, e0 + lip, r0, r0 + lip);
            Patch(Roof, e0 + lip, e0, r0 + lip, r0);
        }
        Box(Roof, c + Vector3.up * (height + 0.02f), new Vector3(ridge * 2.4f, 0.05f, ridge * 2.4f));
        Box(Wood, c + Vector3.up * (height + 0.08f), new Vector3(0.05f, 0.08f, 0.05f));
    }
}
