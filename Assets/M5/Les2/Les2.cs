using UnityEngine;

public class Les2 : MonoBehaviour
{
    [SerializeField] Triangle triangle;
    [SerializeField] Transform AB;
    [SerializeField] Transform BC;
    [SerializeField] Transform AC;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        AB.position = triangle.pointA.position + 0.5f * (triangle.pointB.position - triangle.pointA.position);
        BC.position = triangle.pointB.position + 0.5f * (triangle.pointC.position - triangle.pointB.position);
        AC.position = triangle.pointA.position + 0.5f * (triangle.pointC.position - triangle.pointA.position);
    }
}
