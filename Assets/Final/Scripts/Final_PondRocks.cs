using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_PondRocks : MonoBehaviour
{
    public Final_PondMesh pond;
    [Range(0.2f, 1f)] public float spacing = 0.4f;
    public int seed = 7;

    Mesh mesh;
    int rolls;

    void OnEnable() { Build(); }
    void OnValidate() { if (isActiveAndEnabled) Build(); }

    float Rand()
    {
        rolls++;
        float x = Mathf.Sin(rolls * 12.9898f + seed * 78.233f) * 43758.5453f;
        return x - Mathf.Floor(x);
    }

    float Range(float a, float b) { return a + (b - a) * Rand(); }

    public void Build()
    {
        if (pond == null || pond.outline == null || pond.outline.Length < 3) return;
        if (mesh == null) mesh = new Mesh { name = "Final_PondRocks", hideFlags = HideFlags.DontSave };
        rolls = 0;
        var m = new Final_MeshBuilder(2);

        const int steps = 600;
        float walked = 0f;
        Vector3 prev = Final_Spline.Evaluate(pond.outline, 0f, true);
        int count = 0;
        for (int i = 1; i <= steps; i++)
        {
            Vector3 p = Final_Spline.Evaluate(pond.outline, (float)i / steps, true);
            walked += Vector3.Distance(prev, p);
            Vector3 along = (p - prev).normalized;
            prev = p;
            if (walked < spacing) continue;
            walked -= spacing;
            count++;

            Vector3 outward = Vector3.Cross(Vector3.up, along);
            if (Vector3.Dot(outward, p) < 0f) outward = -outward;

            Rock(m, count % 2, p + outward * Range(0f, 0.18f), Range(0.38f, 0.58f), Range(0.5f, 0.75f));
            if (count % 2 == 0) Rock(m, (count / 2) % 2, p + outward * Range(0.5f, 0.8f), Range(0.2f, 0.34f), 0.65f);
            Rock(m, 1, p - outward * Range(0.3f, 0.5f) + along * Range(-0.2f, 0.2f), Range(0.1f, 0.2f), 0.6f);
        }

        m.Apply(mesh);
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    void Rock(Final_MeshBuilder m, int s, Vector3 center, float r, float squash)
    {
        const int around = 9, rings = 6;
        var p = new Vector3[rings + 1, around];
        float turn = Range(0f, 6.28f);
        float stretch = Range(0.85f, 1.3f);
        Quaternion rot = Quaternion.Euler(0f, turn * Mathf.Rad2Deg, 0f);
        for (int k = 0; k <= rings; k++)
        {
            float lat = Mathf.PI * k / rings - Mathf.PI * 0.5f;
            float pole = (k == 0 || k == rings) ? Range(0.85f, 1.1f) : 0f;
            for (int i = 0; i < around; i++)
            {
                float lon = 2f * Mathf.PI * i / around;
                float bump = pole > 0f ? pole : Range(0.75f, 1.2f);
                var q = new Vector3(Mathf.Cos(lat) * Mathf.Cos(lon) * stretch,
                                    Mathf.Sin(lat) * squash,
                                    Mathf.Cos(lat) * Mathf.Sin(lon));
                p[k, i] = center + rot * q * r * bump + Vector3.up * r * squash * 0.35f;
            }
        }
        for (int k = 0; k < rings; k++)
            for (int i = 0; i < around; i++)
            {
                int j = (i + 1) % around;
                Face(m, s, center, p[k, i], p[k + 1, i], p[k, j]);
                Face(m, s, center, p[k, j], p[k + 1, i], p[k + 1, j]);
            }
    }

    static void Face(Final_MeshBuilder m, int s, Vector3 center, Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 normal = Vector3.Cross(b - a, c - a).normalized;
        if (normal == Vector3.zero) return;
        if (Vector3.Dot(normal, (a + b + c) / 3f - center) < 0f) normal = -normal;
        int i0 = m.Add(a, normal, new Vector2(a.x + a.y, a.z + a.y));
        int i1 = m.Add(b, normal, new Vector2(b.x + b.y, b.z + b.y));
        int i2 = m.Add(c, normal, new Vector2(c.x + c.y, c.z + c.y));
        m.Tri(s, i0, i1, i2);
    }
}
