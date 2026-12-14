using UnityEngine;


public class Les8 : MonoBehaviour
{
    [SerializeField]  Transform[] Points;
   [SerializeField]  PLine[] Lines;
   [SerializeField] GVector[] Vectors;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        
    }

    // Update is called once per frame
    private void Update()
    {
       Vectors[0].vector = Points[1].position - Points[0].position; 
       Vectors[0].transform.position = Points[0].position;
       

    }
}
