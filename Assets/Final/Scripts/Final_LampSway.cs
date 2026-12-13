using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class Final_LampSway : MonoBehaviour
{
    public float maxAngle = 22f;
    public float speed = 1.4f;
    public float gustSpeed = 0.35f;

    Mesh mesh;
    Vector3[] baseVerts, baseNormals;
    Vector3[] verts, normals;

    Transform[] lights;
    Vector3[] lightPos;
    Vector3[] lightFwd;
    Vector3[] lightUp;

    void Start()
    {
        mesh = Instantiate(GetComponent<MeshFilter>().sharedMesh);
        mesh.name = "Final_Lamp_Runtime";
        GetComponent<MeshFilter>().mesh = mesh;

        baseVerts = mesh.vertices;
        baseNormals = mesh.normals;
        verts = new Vector3[baseVerts.Length];
        normals = new Vector3[baseNormals.Length];

        int n = transform.childCount;
        lights = new Transform[n];
        lightPos = new Vector3[n]; lightFwd = new Vector3[n]; lightUp = new Vector3[n];
        for (int i = 0; i < n; i++)
        {
            lights[i] = transform.GetChild(i);
            lightPos[i] = lights[i].localPosition;
            lightFwd[i] = lights[i].localRotation * Vector3.forward;
            lightUp[i]  = lights[i].localRotation * Vector3.up;
        }
    }

    void Update()
    {
        float t = Time.time;
        float gust = 0.55f + 0.45f * Mathf.Sin(t * gustSpeed * Mathf.PI);
        float a = Mathf.Sin(t * speed) * maxAngle * gust * Mathf.Deg2Rad;
        float b = Mathf.Sin(t * speed * 0.73f + 1.3f) * maxAngle * 0.5f * gust * Mathf.Deg2Rad;

        Matrix4x4 M = RotateX(b) * RotateZ(a);

        for (int i = 0; i < baseVerts.Length; i++)
        {
            verts[i] = M.MultiplyPoint3x4(baseVerts[i]);
            normals[i] = M.MultiplyVector(baseNormals[i]);
        }
        mesh.vertices = verts;
        mesh.normals = normals;
        mesh.RecalculateBounds();

        for (int i = 0; i < lights.Length; i++)
        {
            lights[i].localPosition = M.MultiplyPoint3x4(lightPos[i]);
            lights[i].localRotation = Quaternion.LookRotation(M.MultiplyVector(lightFwd[i]),
                                                              M.MultiplyVector(lightUp[i]));
        }
    }

    static Matrix4x4 RotateZ(float a)
    {
        var m = Matrix4x4.identity;
        float c = Mathf.Cos(a), s = Mathf.Sin(a);
        m.m00 = c; m.m01 = -s;
        m.m10 = s; m.m11 = c;
        return m;
    }

    static Matrix4x4 RotateX(float a)
    {
        var m = Matrix4x4.identity;
        float c = Mathf.Cos(a), s = Mathf.Sin(a);
        m.m11 = c; m.m12 = -s;
        m.m21 = s; m.m22 = c;
        return m;
    }
}
