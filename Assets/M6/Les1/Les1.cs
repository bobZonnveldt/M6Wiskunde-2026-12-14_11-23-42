using UnityEngine;

public class Les1 : MonoBehaviour
{
    [SerializeField]
    private Transform[] target;
    [SerializeField]
    private MeshRenderer meshRenderers;
    [SerializeField]
    private MeshFilter meshFilter;
    
    Matrix3x3 matrix = new Matrix3x3(1, 2, 3, 4, 5, 6, 7, 8, 9);
    Mesh mesh;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mesh = new Mesh();
        meshFilter.mesh = mesh;
    }

    // Update is called once per frame
    void Update()
    {
        matrix = new Matrix3x3(target[0].position.x, target[0].position.y, 1,
                            target[1].position.x, target[1].position.y, 1,
                            target[2].position.x, target[2].position.y, 1);
        mesh.vertices = new Vector3[] { target[0].position, target[1].position, target[2].position };
        mesh.triangles = new int[] { 0, 1, 2 };
        mesh.RecalculateNormals();
        meshFilter.mesh = mesh;
        if (matrix.Determinant() < 0)
        {
            meshRenderers.material.color = Color.red;
        }
        else
        {
            meshRenderers.material.color = Color.green;
        }
    }
}
