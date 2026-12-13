using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_HillMesh : MonoBehaviour
{
    public float radius = 10f;
    public float height = 5f;
    [Range(8, 96)] public int around = 48;
    [Range(2, 48)] public int rings = 16;
    public float bumpiness = 0.12f;
    public int seed = 1;

    Mesh mesh;

    void OnEnable() { Build(); }
    void OnValidate() { if (isActiveAndEnabled) Build(); }

    void Build()
    {
        if (mesh == null) mesh = new Mesh { name = "Final_Hill", hideFlags = HideFlags.DontSave };
        mesh.Clear();

        Vector3 p0 = new Vector3(radius, 0f), p1 = new Vector3(radius * 0.75f, height * 0.25f);
        Vector3 p2 = new Vector3(radius * 0.45f, height), p3 = new Vector3(0f, height);

        int w = around + 1;
        var v = new Vector3[w * (rings + 1)];
        var uv = new Vector2[v.Length];
        var tri = new int[around * rings * 6];

        for (int j = 0; j <= rings; j++)
        {
            float t = (float)j / rings;
            Vector3 q = Final_Spline.Bezier(p0, p1, p2, p3, t);
            for (int i = 0; i <= around; i++)
            {
                float a = 2f * Mathf.PI * i / around;
                float bump = 1f + bumpiness * (1f - t) * (Mathf.Sin(a * 3f + seed) + 0.5f * Mathf.Sin(a * 7f + seed * 2.3f));
                v[j * w + i] = new Vector3(Mathf.Cos(a) * q.x * bump, q.y, Mathf.Sin(a) * q.x * bump);
                uv[j * w + i] = new Vector2((float)i / around * 8f, t * 4f);
            }
        }

        int k = 0;
        for (int j = 0; j < rings; j++)
            for (int i = 0; i < around; i++)
            {
                int a = j * w + i, b = a + w;
                tri[k++] = a; tri[k++] = b; tri[k++] = a + 1;
                tri[k++] = a + 1; tri[k++] = b; tri[k++] = b + 1;
            }

        mesh.vertices = v;
        mesh.uv = uv;
        mesh.triangles = tri;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh = mesh;
        var col = GetComponent<MeshCollider>();
        if (col != null) col.sharedMesh = mesh;
    }
}
