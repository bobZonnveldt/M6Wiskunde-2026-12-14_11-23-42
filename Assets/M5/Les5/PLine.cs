using UnityEngine;

public class PLine : MonoBehaviour
{
    [SerializeField] LineRenderer lineRenderer;
    

    
    public Vector3 SupportVector = new Vector3(0, 0, 0);
    public Vector3 DirectionVector = new Vector3(1, 2, 0);
    public float Parameter;
    
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        DirectionVector.Normalize();
        lineRenderer.SetPosition(0, SupportVector -20 * DirectionVector);
        lineRenderer.SetPosition(1, SupportVector +20 * DirectionVector);
        
    }

    public Vector3 IntersectionPoint(PLine otherLine)
    {
        Vector3 p1 = SupportVector;
        Vector3 d1 = DirectionVector;
        Vector3 p2 = otherLine.SupportVector;
        Vector3 d2 = otherLine.DirectionVector;

        float denominator = d1.x * d2.y - d1.y * d2.x;

        if (Mathf.Abs(denominator) < Mathf.Epsilon)
        {
            return Vector3.zero;
        }

        float t = ((p2.x - p1.x) * d2.y - (p2.y - p1.y) * d2.x) / denominator;

        return p1 + t * d1;
    }
}
