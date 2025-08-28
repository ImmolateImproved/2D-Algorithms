using System.Collections.Generic;
using UnityEngine;

public class WaveRingsManager : MonoBehaviour
{
    [SerializeField] private WaveRing ringSettings;
    [SerializeField] private LineRenderer lrPrefab;
    [SerializeField] private Particle particlePrefab;
    [SerializeField] private int ringsCount;

    [Header("Base settings")]
    [SerializeField, Min(1)] private int pointsCount;
    [SerializeField] private Vector3 center;
    [SerializeField] private float baseRadius;
    [SerializeField] private float baseRadiusOffset;
    [SerializeField] private bool lineView = true;
    [SerializeField] private bool objectsView = true;

    [Header("Speed")]
    [SerializeField] private float waveSpeed;
    [SerializeField] private float rotationSpeed;

    [Header("Offset")]
    [SerializeField] private float phaseOffset;
    [SerializeField] private float rotationOffset;

    private float currentRotationOffset;
    private float currentPahaseOffset;

    private LineRenderer[] rings;
    private ParticleWaveRing[] particleRing;

    public IEnumerable<ParticleWaveRing> ParticleWaveRings => particleRing;

    private void Awake()
    {
        ringSettings.Init(pointsCount);
        rings = new LineRenderer[ringsCount];
        particleRing = new ParticleWaveRing[ringsCount];

        for (int i = 0; i < ringsCount; i++)
        {
            rings[i] = Instantiate(lrPrefab, transform);
            rings[i].positionCount = pointsCount;

            particleRing[i] = new ParticleWaveRing(pointsCount, particlePrefab, transform);
        }
    }

    private void Update()
    {
        if (lineView)
        {
            ApplyPointsToLine();
        }

        if (objectsView)
        {
            ApplyPointsToParticles();
        }

        UpdatePhaseAndRotation();
    }

    private void UpdatePhaseAndRotation()
    {
        currentRotationOffset += rotationSpeed * Time.deltaTime;
        currentPahaseOffset += waveSpeed * Time.deltaTime;
    }

    private void ApplyPointsToParticles()
    {
        for (int i = 0; i < particleRing.Length; i++)
        {
            var points = CalculateRingPoints(i + 1);
            particleRing[i].ApplyPoints(points);
        }
    }

    private void ApplyPointsToLine()
    {
        for (int i = 0; i < ringsCount; i++)
        {
            var points = CalculateRingPoints(i + 1);
            rings[i].SetPositions(points);
        }
    }

    private Vector3[] CalculateRingPoints(int i)
    {
        var radius = baseRadius + (baseRadiusOffset * i);
        var rotation = currentRotationOffset + (rotationOffset * i);
        var phase = currentPahaseOffset + (phaseOffset * i);
        var result = ringSettings.CalculateRing(center, radius, rotation, phase);

        return result;
    }
}