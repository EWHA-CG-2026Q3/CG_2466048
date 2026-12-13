using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_GiwaRoof : MonoBehaviour
{
    public float halfX = 3.1f;
    public float halfZ = 3.6f;
    public float height = 1.35f;
    public float ridgeHalf = 1.5f;
    public float lift = 0.35f;
    public float sag = 0.25f;
    [Range(4, 40)] public int cols = 22;
    [Range(2, 16)] public int rows = 8;

    Mesh mesh;
    readonly List<Vector3> v = new List<Vector3>();
    readonly List<int> tile = new List<int>();
    readonly List<int> ridge = new List<int>();

    void OnEnable() { Build(); }
    void OnValidate() { if (isActiveAndEnabled) Build(); }

    public void Build()
    {
        if (mesh == null) mesh = new Mesh { name = "Final_GiwaRoof", hideFlags = HideFlags.DontSave };
        mesh.Clear();
        v.Clear(); tile.Clear(); ridge.Clear();

        var corner = new[] { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(1, 1), new Vector2(-1, 1) };
        for (int side = 0; side < 4; side++)
        {
            Vector2 a = corner[side], b = corner[(side + 1) % 4];
            Vector3 e0 = new Vector3(a.x * halfX, lift, a.y * halfZ);
            Vector3 e2 = new Vector3(b.x * halfX, lift, b.y * halfZ);
            Vector3 e1 = (e0 + e2) * 0.5f;
            e1.y = -lift * 0.7f;
            Vector3 r0 = new Vector3(0, height, a.y * ridgeHalf);
            Vector3 r1 = new Vector3(0, height, b.y * ridgeHalf);

            var p = new Vector3[cols + 1][];
            for (int i = 0; i <= cols; i++)
            {
                float u = (float)i / cols;
                Vector3 eave = Curve(e0, e1, e2, u);
                Vector3 top = Vector3.Lerp(r0, r1, u);
                Vector3 mid = (eave + top) * 0.5f + Vector3.down * sag;
                p[i] = new Vector3[rows + 1];
                for (int j = 0; j <= rows; j++) p[i][j] = Curve(eave, mid, top, (float)j / rows);
            }

            for (int i = 0; i < cols; i++)
            {
                for (int j = 0; j < rows; j++)
                    Patch(tile, p[i][j], p[i + 1][j], p[i][j + 1], p[i + 1][j + 1]);
                Vector3 drop = Vector3.down * 0.1f;
                Patch(ridge, p[i][0] + drop, p[i + 1][0] + drop, p[i][0], p[i + 1][0]);
            }

            for (int i = 1; i < cols; i++) Strip(ridge, p[i], 0.085f, 0.07f);
            Strip(ridge, p[0], 0.2f, 0.17f);
        }

        var main = new Vector3[13];
        for (int i = 0; i < main.Length; i++)
        {
            float u = (float)i / (main.Length - 1);
            float z = Mathf.Lerp(-ridgeHalf - 0.15f, ridgeHalf + 0.15f, u);
            float y = height + 0.04f + 0.18f * (2f * u - 1f) * (2f * u - 1f);
            main[i] = new Vector3(0, y, z);
        }
        Strip(ridge, main, 0.26f, 0.22f);

        mesh.SetVertices(v);
        mesh.subMeshCount = 2;
        mesh.SetTriangles(tile, 0);
        mesh.SetTriangles(ridge, 1);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    static Vector3 Curve(Vector3 p0, Vector3 p1, Vector3 p2, float t)
    {
        return Vector3.Lerp(Vector3.Lerp(p0, p1, t), Vector3.Lerp(p1, p2, t), t);
    }

    void Patch(List<int> tri, Vector3 p00, Vector3 p10, Vector3 p01, Vector3 p11)
    {
        for (int face = 0; face < 2; face++)
        {
            int b = v.Count;
            v.Add(p00); v.Add(p10); v.Add(p01); v.Add(p11);
            if (face == 0) tri.AddRange(new[] { b, b + 2, b + 1, b + 1, b + 2, b + 3 });
            else tri.AddRange(new[] { b, b + 1, b + 2, b + 1, b + 3, b + 2 });
        }
    }

    void Strip(List<int> tri, Vector3[] line, float width, float thick)
    {
        for (int i = 0; i < line.Length - 1; i++)
        {
            Vector3 a = line[i], b = line[i + 1];
            if ((b - a).sqrMagnitude < 0.000001f) continue;
            Vector3 sa = Side(line, i) * width * 0.5f, sb = Side(line, i + 1) * width * 0.5f;
            Vector3 up = Vector3.up * thick;
            Patch(tri, a - sa + up, a + sa + up, b - sb + up, b + sb + up);
            Patch(tri, a - sa, a - sa + up, b - sb, b - sb + up);
            Patch(tri, a + sa, a + sa + up, b + sb, b + sb + up);
            if (i == 0) Patch(tri, a - sa, a + sa, a - sa + up, a + sa + up);
        }
    }

    static Vector3 Side(Vector3[] line, int i)
    {
        Vector3 d = line[Mathf.Min(i + 1, line.Length - 1)] - line[Mathf.Max(i - 1, 0)];
        return Vector3.Cross(Vector3.up, d).normalized;
    }
}
