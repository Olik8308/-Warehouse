using UnityEngine;

public class ConveyorMovement : MonoBehaviour
{
    public float speed = 1.5f;
    public Vector3 direction = Vector3.forward;

    void OnCollisionStay(Collision collision)
    {
        Rigidbody rb = collision.rigidbody;

        if (rb == null)
            return;

        Vector3 movement = direction.normalized * speed;
        Vector3 velocity = rb.linearVelocity;

        rb.linearVelocity = new Vector3(
            movement.x,
            velocity.y,
            movement.z
        );
    }
}
