using System.Collections.Generic;
using UnityEngine;

public class ParticlePlacer : ParticleProvider
{
    [SerializeField] private Particle particlePrefab;
    [SerializeField] private float particleRadius;

    private Vector2 lastSpawnPos;

    private List<Particle> particles = new List<Particle>();

    public override int ParticleCount => particles.Count;

    private void Update()
    {
        if (Input.GetMouseButton(0))
        {
            var mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0;

            if (Vector2.Distance(mousePos, lastSpawnPos) <= particleRadius)
                return;

            lastSpawnPos = mousePos;

            var particle = Instantiate(particlePrefab, mousePos, Quaternion.identity);
            particle.Init(mousePos, particleRadius);
            particles.Add(particle);
        }
    }

    public override Particle GetParticle(int index)
    {
        return particles[index];
    }
}