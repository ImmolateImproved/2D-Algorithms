using UnityEngine;

[System.Serializable]
public struct Spring
{
    public float stiffness;
    public float damper;

    public readonly Vector2 CalculateForce(Vector2 displacement, Vector2 velocity)
    {
        var force = stiffness * displacement - damper * velocity;

        return force;
    }
}