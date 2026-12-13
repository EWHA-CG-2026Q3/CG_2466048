using UnityEngine;

public static class Final_Spline
{
    public static Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float t2 = t * t, t3 = t2 * t;
        return 0.5f * (2f * p1
                       + (-p0 + p2) * t
                       + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2
                       + (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
    }

    public static Vector3 Evaluate(Vector3[] p, float u, bool loop)
    {
        int n = p.Length;
        int segments = loop ? n : n - 1;
        float s = Mathf.Clamp01(u) * segments;
        int i = Mathf.Min((int)s, segments - 1);
        float t = s - i;

        int i0, i1, i2, i3;
        if (loop)
        {
            i0 = (i - 1 + n) % n; i1 = i; i2 = (i + 1) % n; i3 = (i + 2) % n;
        }
        else
        {
            i0 = Mathf.Max(i - 1, 0); i1 = i; i2 = i + 1; i3 = Mathf.Min(i + 2, n - 1);
        }
        return CatmullRom(p[i0], p[i1], p[i2], p[i3], t);
    }

    public static Vector3 Bezier(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float s = 1f - t;
        return s * s * s * p0 + 3f * s * s * t * p1 + 3f * s * t * t * p2 + t * t * t * p3;
    }
}
