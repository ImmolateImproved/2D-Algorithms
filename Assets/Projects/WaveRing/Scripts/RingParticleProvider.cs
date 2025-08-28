using System.Collections.Generic;
using UnityEngine;

public class RingParticleProvider : ParticleProvider
{
    [SerializeField] private WaveRingsManager[] waveRingsManagers;
    private List<Particle> particles;

    public override int ParticleCount => particles.Count;

    private void Start()
    {
        particles = new List<Particle>(100);

        foreach (var ringManager in waveRingsManagers)
        {
            if (!ringManager.gameObject.activeSelf) continue;

            foreach (var ring in ringManager.ParticleWaveRings)
            {
                AddParticles(ring.Particles);
            }
        }
    }

    public override Particle GetParticle(int i)
    {
        return particles[i];
    }

    private void AddParticles(IEnumerable<Particle> particles)
    {
        this.particles.AddRange(particles);
    }
}