using UnityEngine;

[RequireComponent(typeof(Mover))]
public class Particle : MonoBehaviour
{
    private Mover mover;
    private Vector2 basePosition;

    private bool attractionEnabled;

    private void Awake()
    {
        mover = GetComponent<Mover>();
    }

    private void Update()
    {
        if (attractionEnabled)
        {
            AttractToBase();
        }
    }

    private void LateUpdate()
    {
        attractionEnabled = true;
    }

    public void Init(Vector2 basePosition, float radius)
    {
        this.basePosition = basePosition;
        transform.localScale = new Vector3(radius, radius, 1);
    }

    public void SetBasePosition(Vector2 basePosition)
    {
        this.basePosition = basePosition;
    }

    public void SetVelocity(Vector2 velocity)
    {
        mover.SetVelocity(velocity);
        attractionEnabled = false;
    }

    public void Evade(Vector2 target, float factor)
    {
        mover.Seek(target, -factor);
        attractionEnabled = false;
    }

    public void ApplyForce(Vector2 force)
    {
        mover.ApplyForce(force);
        attractionEnabled = false;
    }

    private float DistToBase()
    {
        return Vector2.Distance(transform.position, basePosition);
    }

    private void AttractToBase()
    {
        var springEnabled = mover.CheckAndApplySpring(basePosition);
        if (springEnabled) return;

        mover.Seek(basePosition);
    }
}