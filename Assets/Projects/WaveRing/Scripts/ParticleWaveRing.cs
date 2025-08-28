using System.Collections.Generic;
using UnityEngine;

public class ParticleWaveRing
{
    private Particle[] particles;

    public IEnumerable<Particle> Particles => particles;

    public ParticleWaveRing(int pointsCount, Particle particlePrefab, Transform parent)
    {
        particles = new Particle[pointsCount];

        for (int i = 0; i < particles.Length; i++)
        {
            particles[i] = Object.Instantiate(particlePrefab, parent);
            particles[i].transform.position = Vector3.zero;
        }
    }

    public void ApplyPoints(Vector3[] points)
    {
        for (int i = 0; i < points.Length; i++)
        {
            particles[i].SetBasePosition(points[i]);
        }
    }
}