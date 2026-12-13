using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_CylinderMesh : MonoBehaviour
{
    [Range(3, 64)] public int n = 24;
    public float radius = 0.5f;
    public float height = 2f;
    [Range(0f, 0.6f)] public float jitter = 0f;
    public int seed = 1;

    Mesh mesh;

    void OnEnable() { Build(); }
    void OnValidate() { if (isActiveAndEnabled) Build(); }

    float Radius(int i)
    {
        float x = Mathf.Sin((i % n) * 12.9898f + seed * 78.233f) * 43758.5453f;
        x -= Mathf.Floor(x);
        return radius * (1f + jitter * (x * 2f - 1f));
    }

    public void Build()
    {
        if (mesh == null) mesh = new Mesh { name = "Final_Cylinder", hideFlags = HideFlags.DontSave };
        mesh.Clear();

        var v = new List<Vector3>();
        var uv = new List<Vector2>();
        var tri = new List<int>();

        for (int i = 0; i <= n; i++)
        {
            float a = 2f * Mathf.PI * i / n;
            float x = Mathf.Cos(a) * Radius(i), z = Mathf.Sin(a) * Radius(i);
            v.Add(new Vector3(x, 0, z));      uv.Add(new Vector2((float)i / n, 0));
            v.Add(new Vector3(x, height, z)); uv.Add(new Vector2((float)i / n, 1));
        }
        for (int i = 0; i < n; i++)
        {
            int b = 2 * i;
            tri.Add(b);     tri.Add(b + 1); tri.Add(b + 2);
            tri.Add(b + 1); tri.Add(b + 3); tri.Add(b + 2);
        }

        for (int side = 0; side < 2; side++)
        {
            float y = side == 0 ? height : 0f;
            int center = v.Count;
            v.Add(new Vector3(0, y, 0)); uv.Add(new Vector2(0.5f, 0.5f));
            int ring = v.Count;
            for (int i = 0; i <= n; i++)
            {
                float a = 2f * Mathf.PI * i / n;
                v.Add(new Vector3(Mathf.Cos(a) * Radius(i), y, Mathf.Sin(a) * Radius(i)));
                uv.Add(new Vector2(Mathf.Cos(a) * 0.5f + 0.5f, Mathf.Sin(a) * 0.5f + 0.5f));
            }
            for (int i = 0; i < n; i++)
            {
                tri.Add(center);
                tri.Add(ring + (side == 0 ? i + 1 : i));
                tri.Add(ring + (side == 0 ? i : i + 1));
            }
        }

        mesh.SetVertices(v);
        mesh.SetUVs(0, uv);
        mesh.SetTriangles(tri, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }
}
