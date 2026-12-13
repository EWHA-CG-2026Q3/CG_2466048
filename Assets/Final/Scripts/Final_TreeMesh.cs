using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_TreeMesh : MonoBehaviour
{
    public enum Kind { Pine, Plum }

    public Kind kind = Kind.Pine;
    [Range(5, 16)] public int n = 9;
    public float size = 1f;
    public int seed = 1;
    [Range(0.2f, 1.5f)] public float detail = 1f;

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
        if (mesh == null) mesh = new Mesh { name = "Final_Tree", hideFlags = HideFlags.DontSave };
        rolls = 0;
        var m = new Final_MeshBuilder(3);
        if (kind == Kind.Pine) Pine(m); else Plum(m);
        m.Apply(mesh);
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    void Pine(Final_MeshBuilder m)
    {
        float h = 4f * size;
        float bend = Range(0.35f, 0.75f) * size;
        float turn = Range(0f, 6.28f);
        var lean = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn)) * bend;

        Vector3 p0 = Vector3.zero;
        Vector3 p1 = lean * 1.3f + Vector3.up * h * 0.35f;
        Vector3 p2 = -lean * 0.9f + Vector3.up * h * 0.68f;
        Vector3 p3 = lean * 0.4f + Vector3.up * h;
        m.Tube(0, p0, p1, p2, p3, 0.24f * size, 0.06f * size, 14, n);

        const int branches = 7;
        for (int i = 0; i < branches; i++)
        {
            float t = 0.36f + 0.56f * i / (branches - 1);
            Vector3 root = Final_Spline.Bezier(p0, p1, p2, p3, t);
            float a = turn + i * 2.4f + Range(-0.3f, 0.3f);
            var dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            float len = (2.0f - 1.2f * t) * size * Range(0.85f, 1.15f);

            Vector3 q1 = root + dir * len * 0.35f + Vector3.up * len * 0.28f;
            Vector3 q2 = root + dir * len * 0.7f - Vector3.up * len * 0.02f;
            Vector3 q3 = root + dir * len + Vector3.up * len * 0.16f;
            m.Tube(0, root, q1, q2, q3, 0.09f * size * (1.15f - t), 0.025f * size, 8, 6);

            Pad(m, q3, (1.08f - 0.5f * t) * size);
        }
        Pad(m, p3, 0.7f * size);
    }

    void Pad(Final_MeshBuilder m, Vector3 center, float r)
    {
        const int around = 14, rings = 4;
        float height = r * 0.34f;
        var rim = new float[around];
        for (int i = 0; i < around; i++) rim[i] = r * Range(0.75f, 1.1f);

        int top = m.Add(center + Vector3.up * height, Vector3.up, Vector2.zero);
        int first = m.v.Count;
        for (int k = 1; k <= rings; k++)
        {
            float f = (float)k / rings;
            for (int i = 0; i < around; i++)
            {
                float a = 2f * Mathf.PI * i / around;
                var outDir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                Vector3 p = center + outDir * rim[i] * f + Vector3.up * height * (1f - f * f);
                Vector3 normal = (outDir * (2f * height * f) + Vector3.up * r).normalized;
                m.Add(p, normal, new Vector2((float)i / around, f));
            }
        }
        for (int i = 0; i < around; i++)
        {
            int j = (i + 1) % around;
            m.Tri(1, top, first + i, first + j);
            for (int k = 0; k < rings - 1; k++)
            {
                int a = first + k * around, b = a + around;
                m.Tri(1, a + i, b + i, a + j);
                m.Tri(1, a + j, b + i, b + j);
            }
        }

        int bottom = m.Add(center - Vector3.up * r * 0.1f, Vector3.down, Vector2.zero);
        int edge = m.v.Count;
        for (int i = 0; i < around; i++)
        {
            float a = 2f * Mathf.PI * i / around;
            m.Add(center + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * rim[i], Vector3.down, Vector2.zero);
        }
        for (int i = 0; i < around; i++) m.Tri(1, bottom, edge + i, edge + (i + 1) % around);

        int tufts = Mathf.RoundToInt(75 * detail);
        for (int i = 0; i < tufts; i++)
        {
            float a = Range(0f, 6.2832f);
            float f = Mathf.Sqrt(Rand()) * 1.02f;
            var outDir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            Vector3 p = center + outDir * r * f * 0.95f + Vector3.up * height * Mathf.Max(0f, 1f - f * f);
            Vector3 normal = (outDir * f * 0.8f + Vector3.up).normalized;
            Tuft(m, i % 3 == 0 ? 1 : 2, p, normal, r * 0.26f);
        }
    }

    void Tuft(Final_MeshBuilder m, int s, Vector3 p, Vector3 normal, float len)
    {
        Vector3 x = Vector3.Cross(normal, Vector3.forward).normalized;
        Vector3 z = Vector3.Cross(x, normal);
        const int needles = 6;
        float spin = Range(0f, 6.28f);
        for (int i = 0; i < needles; i++)
        {
            float a = spin + 2f * Mathf.PI * i / needles;
            Vector3 flat = x * Mathf.Cos(a) + z * Mathf.Sin(a);
            Vector3 tip = p + (flat + normal * 0.6f).normalized * len * Range(0.8f, 1.2f);
            Vector3 w = Vector3.Cross(flat, normal) * len * 0.09f;
            m.Tri(s, m.Add(p - w, normal, Vector2.zero), m.Add(tip, normal, Vector2.up), m.Add(p + w, normal, Vector2.right));
        }
    }

    void Plum(Final_MeshBuilder m)
    {
        float turn = Range(0f, 6.28f);
        var lean = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn)) * 0.55f * size;
        Vector3 p0 = Vector3.zero;
        Vector3 p1 = lean * 0.9f + Vector3.up * 0.7f * size;
        Vector3 p2 = -lean * 0.4f + Vector3.up * 1.3f * size;
        Vector3 p3 = lean * 0.3f + Vector3.up * 1.8f * size;
        m.Tube(0, p0, p1, p2, p3, 0.22f * size, 0.12f * size, 10, n);

        const int limbs = 6;
        for (int i = 0; i < limbs; i++)
        {
            float t = 0.55f + 0.45f * i / (limbs - 1);
            Vector3 root = Final_Spline.Bezier(p0, p1, p2, p3, t);
            float a = turn + i * 2.4f;
            var dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            float len = Range(1.1f, 1.7f) * size;

            Vector3 q1 = root + dir * len * 0.45f + Vector3.up * len * 0.15f;
            Vector3 q2 = root + dir * len * 0.55f + Vector3.up * len * 0.75f;
            Vector3 q3 = root + dir * len + Vector3.up * len * Range(0.6f, 1f);
            m.Tube(0, root, q1, q2, q3, 0.09f * size, 0.02f * size, 9, 6);
            Flowers(m, root, q1, q2, q3, 0.3f);

            for (int k = 0; k < 2; k++)
            {
                Vector3 s0 = Final_Spline.Bezier(root, q1, q2, q3, 0.4f + 0.3f * k);
                Vector3 offset = new Vector3(Range(-1f, 1f), Range(0.1f, 0.9f), Range(-1f, 1f)).normalized * len * 0.5f;
                Vector3 s1 = s0 + offset * 0.3f + Vector3.up * 0.1f * size;
                Vector3 s2 = s0 + offset * 0.7f;
                Vector3 s3 = s0 + offset;
                m.Tube(0, s0, s1, s2, s3, 0.035f * size, 0.012f * size, 5, 5);
                Flowers(m, s0, s1, s2, s3, 0.15f);
            }
        }
    }

    void Flowers(Final_MeshBuilder m, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float from)
    {
        int count = Mathf.RoundToInt(22 * detail);
        for (int i = 0; i < count; i++)
        {
            Vector3 c = Final_Spline.Bezier(p0, p1, p2, p3, Range(from, 1f));
            c += new Vector3(Range(-1f, 1f), Range(-0.7f, 1f), Range(-1f, 1f)) * 0.14f * size;
            Flower(m, i % 3 == 0 ? 2 : 1, c, Range(0.06f, 0.1f) * size);
        }
    }

    void Flower(Final_MeshBuilder m, int s, Vector3 c, float r)
    {
        Vector3 normal = new Vector3(Range(-0.6f, 0.6f), 1f, Range(-0.9f, 0.3f)).normalized;
        Vector3 x = Vector3.Cross(normal, Vector3.forward).normalized;
        Vector3 z = Vector3.Cross(x, normal);
        int center = m.Add(c, normal, Vector2.zero);
        for (int i = 0; i < 5; i++)
        {
            float a = 2f * Mathf.PI * i / 5f;
            float w = 0.55f;
            int left = m.Add(c + (x * Mathf.Cos(a - w) + z * Mathf.Sin(a - w)) * r * 0.85f, normal, Vector2.right);
            int tip = m.Add(c + (x * Mathf.Cos(a) + z * Mathf.Sin(a)) * r * 1.15f + normal * r * 0.3f, normal, Vector2.one);
            int right = m.Add(c + (x * Mathf.Cos(a + w) + z * Mathf.Sin(a + w)) * r * 0.85f, normal, Vector2.up);
            m.Tri(s, center, left, tip);
            m.Tri(s, center, tip, right);
        }
    }
}
