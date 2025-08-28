using System.Collections;
using Unity.Mathematics;
using UnityEngine;

public class DotWave : MonoBehaviour
{
    public Transform dotPrefab;
    public int waveSize;
    public float dotSize;

    public float speedMultiplier;

    private Transform[,] dotWave;

    private void Start()
    {
        dotWave = new Transform[waveSize, waveSize];

        for (int i = 0; i < waveSize; i++)
        {
            for (int j = 0; j < waveSize; j++)
            {
                var dot = Instantiate(dotPrefab);

                dotWave[i, j] = dot;
            }
        }
    }

    private void Update()
    {
        for (int i = 0; i < waveSize; i++)
        {
            var newI = math.remap(0, waveSize - 1, 0, math.PI2, i);
            var sinX = Mathf.Sin(newI + Time.time * speedMultiplier);

            for (int j = 0; j < waveSize; j++)
            {
                var newJ = math.remap(0, waveSize - 1, 0, math.PI2, j);
                var sinY = Mathf.Sin(newJ + Time.time * speedMultiplier);

                var pos = new Vector3
                {
                    x = i * dotSize + sinX,
                    y = j * dotSize + sinY
                };

                dotWave[i, j].position = pos;
            }
        }
    }
}