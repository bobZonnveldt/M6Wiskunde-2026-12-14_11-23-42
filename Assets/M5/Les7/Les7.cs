using System.Numerics;
using UnityEngine;

public class Les7 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] Transform A;
    [SerializeField] GVector[] vectors;
    float angle = 0;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        vectors[0].vector = A.position;
        vectors[1].vector = new UnityEngine.Vector3(A.position.x, 0, 0);
        vectors[2].vector = new UnityEngine.Vector3(0, A.position.y, 0);

        angle = Mathf.Atan2(vectors[0].vector.y, vectors[0].vector.x);
    }
}
