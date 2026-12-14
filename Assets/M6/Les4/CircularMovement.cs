using UnityEngine;

public class CircularMovement : MonoBehaviour
{
    [SerializeField] Transform centerPoint;
    public float radius = 3f;
    public float speed = 2f;
    private float angle = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        angle += speed * Time.deltaTime; 
        float x = radius * Mathf.Cos(angle);
        float y = radius * Mathf.Sin(angle);
        Vector3 centerPosition = centerPoint != null ? centerPoint.position : Vector3.zero;
        transform.position = centerPosition + new Vector3(x, y, 0f);
    }   
}
