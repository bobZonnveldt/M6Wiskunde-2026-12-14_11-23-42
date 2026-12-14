using UnityEngine;

public class GVector : MonoBehaviour
{

    public Vector3 vector = new Vector3(2, 3, 0);

    [SerializeField] Transform head;
    [SerializeField] LineRenderer lr;

    public Color Color { get; internal set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        lr.SetPosition(0, new Vector3(0, 0, 0));
        lr.SetPosition(1, new Vector3(vector.magnitude, 0, 0));
        head.localPosition = new Vector3(vector.magnitude-0.2f, 0, 0);
        transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(vector.y, vector.x) * Mathf.Rad2Deg);
    }
}