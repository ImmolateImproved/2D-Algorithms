using UnityEngine;

public class Repulsor : MonoBehaviour
{
    [SerializeField] ParticleProvider particleProvider;
    [SerializeField] private float repulsionRadius;
    [SerializeField] private float repulsionFactor;
    [SerializeField] private float velocityRadius;
    [SerializeField] private float velocityFactor;
    [SerializeField] private bool repulsionEnabled;

    private void Update()
    {
        SetRepulsionEnableState();

        if (repulsionEnabled)
        {
            Repulse();
        }
    }

    private void SetRepulsionEnableState()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            repulsionEnabled = !repulsionEnabled;
        }
    }

    private void Repulse()
    {
        var mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        for (int i = 0; i < particleProvider.ParticleCount; i++)
        {
            var particle = particleProvider.GetParticle(i);

            var displacement = particle.transform.position - mousePos;

            var dist = displacement.magnitude;

            if (displacement.magnitude <= repulsionRadius)
            {
                if (dist <= velocityRadius)
                {
                    var velocity = displacement.normalized * velocityFactor;

                    particle.SetVelocity(velocity);
                }
                else
                {
                    particle.Evade(mousePos, repulsionFactor);
                }
            }
        }
    }
}