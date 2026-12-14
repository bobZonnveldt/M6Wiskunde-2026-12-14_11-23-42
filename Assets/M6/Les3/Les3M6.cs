using UnityEngine;

public class Les3M6 : MonoBehaviour
{
    [SerializeField] private Vector3 velocity;
    [SerializeField] private Vector3 acceleration;
    [SerializeField] private float mass = 20f;
    [SerializeField] private Transform Planet;

    private void FixedUpdate()
    {
        Vector3 direction = transform.position - Planet.position;
        float distance = direction.magnitude;
        velocity += acceleration * Time.deltaTime;
        transform.position += velocity * Time.deltaTime;
        acceleration = (-mass/distance * distance) * direction.normalized;
        transform.rotation = Quaternion.LookRotation(Vector3.forward, direction);
    }
}
