using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_PondMesh : MonoBehaviour
{
    public Vector3[] outline;
    [Range(16, 256)] public int samples = 96;

    Mesh mesh;

    void OnEnable() { Build(); }
    void OnValidate() { if (isActiveAndEnabled) Build(); }

    public void Build()
    {
        if (outline == null || outline.Length < 3) return;
        if (mesh == null) mesh = new Mesh { name = "Final_Pond", hideFlags = HideFlags.DontSave };
        mesh.Clear();

        var v = new Vector3[samples + 1];
        var uv = new Vector2[samples + 1];
        var tri = new int[samples * 3];
        v[0] = Vector3.zero;
        uv[0] = new Vector2(0.5f, 0.5f);
        for (int i = 0; i < samples; i++)
        {
            v[i + 1] = Final_Spline.Evaluate(outline, (float)i / samples, true);
            uv[i + 1] = new Vector2(v[i + 1].x / 8f + 0.5f, v[i + 1].z / 8f + 0.5f);
        }
        for (int i = 0; i < samples; i++)
        {
            tri[i * 3] = 0;
            tri[i * 3 + 1] = (i + 1) % samples + 1;
            tri[i * 3 + 2] = i + 1;
        }
        mesh.vertices = v;
        mesh.uv = uv;
        mesh.triangles = tri;
        mesh.RecalculateNormals();
        if (mesh.normals[0].y < 0f)
        {
            System.Array.Reverse(tri);
            mesh.triangles = tri;
            mesh.RecalculateNormals();
        }
        mesh.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }
}
