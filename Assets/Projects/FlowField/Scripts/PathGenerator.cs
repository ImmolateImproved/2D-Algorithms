using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class PathGenerator : MonoBehaviour
{
    [SerializeField, Min(0.0001f)] private float scale;

    [SerializeField] private Transform platformPrefab;
    [SerializeField] private List<Transform> platforms;
    [Header("Line")]
    [SerializeField] private LineRenderer lr;
    [SerializeField] private int iterationsCount;
    [SerializeField] private float moveSpeed;
    [SerializeField] private Vector2 startPos;

    [SerializeField] private Vector2 currentPos;

    private int prevIterationsCount;

    private void Awake()
    {
        Init();
        platforms = new List<Transform>(iterationsCount);
    }

    private void Update()
    {
        if (prevIterationsCount != iterationsCount)
        {
            Init();
        }
        GeneratePath();
    }

    private void SpawnPlatform(Vector3 pos)
    {
        var platform = Instantiate(platformPrefab, pos, Quaternion.identity, transform);
        platforms.Add(platform);
    }

    private void Init()
    {
        lr.positionCount = iterationsCount;
        prevIterationsCount = iterationsCount;
    }

    private void GeneratePath()
    {
        currentPos = startPos;
        for (int i = 0; i < iterationsCount; i++)
        {
            var curOffset = currentPos;
            var n = noise.snoise(curOffset * scale);
            var dir = (Vector2)DicretionFromAngle(n);

            currentPos += moveSpeed * dir;
            lr.SetPosition(i, currentPos);

            if (platforms.Count < iterationsCount)
            {
                SpawnPlatform(currentPos);
            }
            else
            {
                platforms[i].position = currentPos;
            }
        }
    }

    private Vector3 DicretionFromAngle(float a)
    {
        math.sincos(a, out var s, out var c);

        var dir = new Vector3
        {
            x = c,
            y = s
        };

        return dir;
    }
}