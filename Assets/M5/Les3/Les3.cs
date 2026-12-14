using UnityEngine;

public class Les3 : MonoBehaviour
{
    Vector3 SupportVector;
    [SerializeField] Transform A;
    [SerializeField] GVector GVector;

    [SerializeField] Transform  B;
    [SerializeField] GVector BVector;
    [SerializeField] LineRenderer LR;
    Vector3 DirectionVector;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       SupportVector =  new Vector3(A.position.x, A.position.y, 0);
       GVector.vector = SupportVector;

        DirectionVector = B.position - A.position;
        DirectionVector = DirectionVector.normalized;
        BVector.transform.localPosition = new Vector3(A.position.x, A.position.y, 0);
        BVector.vector = DirectionVector;

        LR.SetPosition(0, SupportVector + -6 * DirectionVector);
        LR.SetPosition(1, SupportVector + 6 * DirectionVector);
    }
}
