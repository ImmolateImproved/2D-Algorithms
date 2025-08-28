using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField] private float maxSpeed;
    [SerializeField] private float seekSpeed;
    [SerializeField] private float seekForce;
    [SerializeField] private float springEnableRadius;
    [SerializeField] Spring spring;

    private Vector2 velocity;
    private Vector2 acceleration;

    private void LateUpdate()
    {
        PhysicsStep();
    }

    public void Seek(Vector2 target, float factor = 1)
    {
        var desired = target - (Vector2)transform.position;
        desired.Normalize();
        desired *= seekSpeed * factor;

        var steer = desired - velocity;
        steer = Vector2.ClampMagnitude(steer, seekForce);

        ApplyForce(steer);
    }

    public bool CheckAndApplySpring(Vector2 target)
    {
        var displacement = target - (Vector2)transform.position;

        var springEnabled = displacement.magnitude < springEnableRadius;

        if (springEnabled)
        {
            ApplySpringForce(displacement);
        };

        return springEnabled;
    }

    public void ApplySpringForce(Vector2 displacement)
    {
        var force = spring.CalculateForce(displacement, velocity);
        ApplyForce(force);
    }

    public void ApplyForce(Vector2 force)
    {
        acceleration += force;
    }

    public void SetVelocity(Vector2 velocity)
    {
        acceleration = Vector2.zero;
        this.velocity = velocity;
    }

    private void PhysicsStep()
    {
        var dt = Time.deltaTime;

        transform.position += (Vector3)velocity * dt;
        velocity += acceleration * dt;
        velocity = Vector2.ClampMagnitude(velocity, maxSpeed);

        acceleration = default;
    }
}