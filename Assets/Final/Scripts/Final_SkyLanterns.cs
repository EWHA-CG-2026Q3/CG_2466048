using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_SkyLanterns : MonoBehaviour
{
    public int count = 36;
    public float innerRadius = 7f;
    public float outerRadius = 34f;
    public float minHeight = 4.5f;
    public float maxHeight = 20f;
    public float riseSpeed = 0.22f;
    public float size = 0.8f;
    public int seed = 3;

    const int N = 10;
    const int Colors = 3;

    Mesh mesh;
    Vector3[] shapeVerts;
    List<int> paperTris, leafTris;
    Vector3[] verts;

    void OnEnable() { Build(); }
    void OnValidate() { if (isActiveAndEnabled) Build(); }

    void Update()
    {
        if (Application.isPlaying) Move(Time.time);
    }

    float Rand(int k, float salt)
    {
        float x = Mathf.Sin((k + seed * 17) * 12.9898f + salt * 78.233f) * 43758.5453f;
        return x - Mathf.Floor(x);
    }

    void MakeShape()
    {
        var v = new List<Vector3>();
        paperTris = new List<int>();
        leafTris = new List<int>();

        const int rings = 6;
        Vector2 p0 = new Vector2(0.16f, 0f), p1 = new Vector2(0.52f, 0.08f),
                p2 = new Vector2(0.50f, 0.52f), p3 = new Vector2(0.20f, 0.60f);
        for (int j = 0; j <= rings; j++)
        {
            float t = (float)j / rings;
            Vector2 a = Vector2.Lerp(p0, p1, t), b = Vector2.Lerp(p1, p2, t), c = Vector2.Lerp(p2, p3, t);
            Vector2 q = Vector2.Lerp(Vector2.Lerp(a, b, t), Vector2.Lerp(b, c, t), t);
            for (int i = 0; i < N; i++)
            {
                float ang = 2f * Mathf.PI * i / N;
                v.Add(new Vector3(Mathf.Cos(ang) * q.x, q.y, Mathf.Sin(ang) * q.x));
            }
        }
        for (int j = 0; j < rings; j++)
            for (int i = 0; i < N; i++)
            {
                int a = j * N + i, b = j * N + (i + 1) % N;
                Quad(paperTris, a, a + N, b + N, b);
            }

        for (int i = 0; i < N; i++)
        {
            float a0 = 2f * Mathf.PI * i / N, a1 = 2f * Mathf.PI * (i + 1) / N, am = (a0 + a1) * 0.5f;
            int s = v.Count;
            v.Add(Ring(am, 0.17f, -0.02f));
            v.Add(Ring(a0, 0.47f, 0.13f));
            v.Add(Ring(am, 0.56f, 0.30f));
            v.Add(Ring(a1, 0.47f, 0.13f));
            Quad(leafTris, s, s + 1, s + 2, s + 3);
        }

        for (int k = 0; k < 2; k++)
        {
            int s = v.Count;
            Vector3 side = k == 0 ? new Vector3(0.035f, 0, 0) : new Vector3(0, 0, 0.035f);
            v.Add(new Vector3(0, -0.02f, 0) - side);
            v.Add(new Vector3(0, -0.02f, 0) + side);
            v.Add(new Vector3(0, -0.45f, 0) + side * 0.4f);
            v.Add(new Vector3(0, -0.45f, 0) - side * 0.4f);
            Quad(leafTris, s, s + 1, s + 2, s + 3);
        }
        shapeVerts = v.ToArray();
    }

    static Vector3 Ring(float a, float r, float y) => new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);

    static void Quad(List<int> t, int a, int b, int c, int d)
    {
        t.Add(a); t.Add(b); t.Add(c);
        t.Add(a); t.Add(c); t.Add(d);
    }

    public void Build()
    {
        MakeShape();
        int vc = shapeVerts.Length;
        verts = new Vector3[vc * count];

        var sub = new List<int>[Colors + 1];
        for (int s = 0; s <= Colors; s++) sub[s] = new List<int>();
        for (int k = 0; k < count; k++)
        {
            foreach (int i in paperTris) sub[k % Colors].Add(i + k * vc);
            foreach (int i in leafTris) sub[Colors].Add(i + k * vc);
        }

        if (mesh == null) mesh = new Mesh { name = "Final_SkyLanterns", hideFlags = HideFlags.DontSave };
        mesh.Clear();
        mesh.MarkDynamic();
        Fill(0f);
        mesh.vertices = verts;
        mesh.subMeshCount = sub.Length;
        for (int s = 0; s < sub.Length; s++) mesh.SetTriangles(sub[s], s);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    void Move(float time)
    {
        if (mesh == null) return;
        Fill(time);
        mesh.vertices = verts;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }

    void Fill(float time)
    {
        float span = maxHeight - minHeight;
        for (int k = 0; k < count; k++)
        {
            float around = 2f * Mathf.PI * (k + Rand(k, 1f) * 0.8f) / count;
            float dist = Mathf.Lerp(innerRadius, outerRadius, Rand(k, 2f));
            float life = Mathf.Repeat(Rand(k, 3f) + time * riseSpeed / span, 1f);
            float phase = Rand(k, 4f) * 6.28f;

            var pos = new Vector3(Mathf.Cos(around) * dist, minHeight + span * life, Mathf.Sin(around) * dist);
            pos.x += Mathf.Sin(time * 0.31f + phase) * 0.8f;
            pos.z += Mathf.Cos(time * 0.23f + phase) * 0.8f;

            float grow = Mathf.Clamp01(Mathf.Min(life, 1f - life) * 8f);
            float s = size * (0.7f + Rand(k, 5f) * 0.6f) * grow;

            Matrix4x4 M = Translate(pos)
                        * RotateY(phase + time * 0.25f)
                        * RotateZ(Mathf.Sin(time * 0.9f + phase) * 0.14f)
                        * Scale(s);

            int vc = shapeVerts.Length;
            for (int i = 0; i < vc; i++) verts[k * vc + i] = M.MultiplyPoint3x4(shapeVerts[i]);
        }
    }

    static Matrix4x4 Translate(Vector3 t)
    {
        var m = Matrix4x4.identity;
        m.m03 = t.x; m.m13 = t.y; m.m23 = t.z;
        return m;
    }

    static Matrix4x4 RotateY(float a)
    {
        var m = Matrix4x4.identity;
        m.m00 = Mathf.Cos(a);  m.m02 = Mathf.Sin(a);
        m.m20 = -Mathf.Sin(a); m.m22 = Mathf.Cos(a);
        return m;
    }

    static Matrix4x4 RotateZ(float a)
    {
        var m = Matrix4x4.identity;
        m.m00 = Mathf.Cos(a); m.m01 = -Mathf.Sin(a);
        m.m10 = Mathf.Sin(a); m.m11 = Mathf.Cos(a);
        return m;
    }

    static Matrix4x4 Scale(float s)
    {
        var m = Matrix4x4.identity;
        m.m00 = s; m.m11 = s; m.m22 = s;
        return m;
    }
}
