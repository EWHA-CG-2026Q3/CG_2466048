using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_MountainRidge : MonoBehaviour
{
    public Vector3[] points;
    [Range(8, 400)] public int samples = 160;

    Mesh mesh;

    void OnEnable() { Build(); }
    void OnValidate() { if (isActiveAndEnabled) Build(); }

    public void Build()
    {
        if (points == null || points.Length < 2) return;
        if (mesh == null) mesh = new Mesh { name = "Final_Ridge", hideFlags = HideFlags.DontSave };
        mesh.Clear();

        var v = new Vector3[(samples + 1) * 2];
        var tri = new int[samples * 6];
        for (int i = 0; i <= samples; i++)
        {
            Vector3 top = Final_Spline.Evaluate(points, (float)i / samples, false);
            v[i * 2] = new Vector3(top.x, -1f, top.z);
            v[i * 2 + 1] = top;
        }
        for (int i = 0; i < samples; i++)
        {
            int b = i * 2, k = i * 6;
            tri[k] = b; tri[k + 1] = b + 1; tri[k + 2] = b + 2;
            tri[k + 3] = b + 2; tri[k + 4] = b + 1; tri[k + 5] = b + 3;
        }
        mesh.vertices = v;
        mesh.triangles = tri;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }
}
