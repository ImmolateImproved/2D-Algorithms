using Unity.Mathematics;
using UnityEngine;

public class Oscillation : MonoBehaviour
{
    public Transform particlePrefab;
    public LineRenderer lrPrefab;

    public LineRenderer circleLR;
    public bool drawLine;
    public float circleRadius;
    public int particleCount;

    private CircleParticle[] particles;

    private void Awake()
    {
        DrawCircle();
        SpawnParticles(particleCount);
    }

    private void Update()
    {
        foreach (var item in particles)
        {
            item.Move();
        }
    }

    private void SpawnParticles(int count)
    {
        particles = new CircleParticle[count];

        var angleStep = 360f / count;

        var particlesParent = new GameObject("Particles").transform;
        var linesParent = new GameObject("Lines").transform;

        for (int i = 0; i < count; i++)
        {
            var particle = Instantiate(particlePrefab, particlesParent);
            var lr = Instantiate(lrPrefab, linesParent);

            particles[i] = new CircleParticle(particle, lr, Vector3.zero, circleRadius, angleStep * i);

            if (drawLine)
            {
                particles[i].DrawLine();
            }
        }
    }

    private void DrawCircle()
    {
        const int vertexCount = 60;

        circleLR.positionCount = vertexCount;

        var angleStep = 360f / vertexCount;

        for (int i = 0; i < vertexCount; i++)
        {
            var angle = angleStep * i;

            var x = circleRadius * Mathf.Cos(angle * Mathf.Deg2Rad);
            var y = circleRadius * Mathf.Sin(angle * Mathf.Deg2Rad);

            var pos = new Vector3(x, y, 0);

            circleLR.SetPosition(i, pos);
        }
    }
}

public class CircleParticle
{
    private Transform particle;
    private LineRenderer lr;

    private Vector3 point1;
    private Vector3 point2;

    private Vector3 center;
    private float radius;
    private float angle;

    public CircleParticle(Transform particle, LineRenderer lr, Vector3 center, float radius, float angle)
    {
        this.particle = particle;
        this.lr = lr;

        this.center = center;
        this.radius = radius;
        this.angle = angle * Mathf.Deg2Rad;

        InitPoints();
    }

    private void InitPoints()
    {
        var x = radius * Mathf.Cos(angle);
        var y = radius * Mathf.Sin(angle);

        point1 = center + new Vector3(x, y, 0);
        point2 = center - new Vector3(x, y, 0);
    }

    public void Move()
    {
        var sin = math.remap(-1, 1, 0, 1, Mathf.Sin(Time.time + angle));
        var pos = Vector3.Lerp(point1, point2, sin);

        particle.position = pos;
    }

    public void DrawLine()
    {
        lr.SetPosition(0, point1);
        lr.SetPosition(1, point2);
    }
}