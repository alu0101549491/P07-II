using UnityEngine;

public class Movement : MonoBehaviour
{
    [SerializeField] private GameObject referenceObject;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float rotationSpeed = 10f;
    private Vector3 targetPosition;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        targetPosition = referenceObject.transform.position;
    }

    void FixedUpdate()
    {
        if ((targetPosition - rb.position).magnitude < 0.5f) return;
        RotateTowards(targetPosition, rotationSpeed);
        MoveTowards(targetPosition, speed);
    }

    void RotateTowards(Vector3 target, float rotationSpeed)
    {
        target.y = rb.position.y;
        Vector3 direction = (target - rb.position).normalized;
        if (direction.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(direction, Vector3.up);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRot, rotationSpeed * Time.fixedDeltaTime));
        }
    }

    void MoveTowards(Vector3 target, float speed)
    {
        Vector3 direction = (target - rb.position).normalized;
        Vector3 movement = direction * speed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + movement);
    }
}
