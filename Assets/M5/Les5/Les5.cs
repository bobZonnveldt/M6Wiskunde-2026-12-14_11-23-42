using UnityEngine;

public class Les5 : MonoBehaviour
{
    [SerializeField] Transform A;
    [SerializeField] Transform B;
    [SerializeField] Transform C;
    [SerializeField] Transform D;

    [SerializeField] PLine Line1;
    [SerializeField] PLine Line2;

    [SerializeField] Transform IntersectionPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Line1.SupportVector = A.position;
        Line1.DirectionVector = B.position - A.position;

        Line2.SupportVector = C.position;
        Line2.DirectionVector = D.position - C.position;
        IntersectionPoint.position = Line1.IntersectionPoint(Line2);
    }
}
