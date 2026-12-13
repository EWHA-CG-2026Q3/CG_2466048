  using UnityEngine;

  [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
  public class Final_HeptagonMesh : MonoBehaviour
  {
    void Start()
    {
        Vector3[] vertices = new Vector3[]
        {
            new Vector3( 0.00f,  3.00f, 0f),
            new Vector3( 1.56f,  2.25f, 0f),
            new Vector3( 1.95f,  0.55f, 0f),
            new Vector3( 0.87f, -0.80f, 0f),
            new Vector3(-0.87f, -0.80f, 0f),
            new Vector3(-1.95f,  0.55f, 0f),
            new Vector3(-1.56f,  2.25f, 0f),
        };

        int[] triangles = new int[]
        {
            0, 1, 2,
            0, 2, 3,
            0, 3, 4,
            0, 4, 5,
            0, 5, 6,
        };

        Mesh mesh = new Mesh();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        GetComponent<MeshFilter>().mesh = mesh;
    }
}
