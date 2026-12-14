using UnityEngine;

public class Triangle : MonoBehaviour
{
    [SerializeField] public Transform pointA;
    [SerializeField] public Transform pointB;
    [SerializeField] public Transform pointC;

    [SerializeField] LineRenderer lr;

    void Start()
    {
        
    }

    void Update()
    {
        lr.SetPosition(0, pointA.localPosition);
        lr.SetPosition(1, pointB.localPosition);
        lr.SetPosition(2, pointC.localPosition);

    }
}