using UnityEngine;

public abstract class ParticleProvider : MonoBehaviour
{
    public abstract int ParticleCount { get; }

    public abstract Particle GetParticle(int i);
}
