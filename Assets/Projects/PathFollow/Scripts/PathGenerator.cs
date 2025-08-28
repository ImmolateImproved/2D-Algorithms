using UnityEngine;

public class PathGenerator : MonoBehaviour
{
    [SerializeField] private PathView pathView;
    [SerializeField] private Vector2 startPosition;
    [SerializeField] private int vertexCount;
    [SerializeField] private float horizontalSegmentLength;
    [SerializeField] private float verticalSegmentLength;
    [SerializeField] private float noiseIncrement;
    private float noiseOffset;

    private Vector2[] path;

    public int PositionCount => path.Length;

    private void Update()
    {
        Init();
    }

    public void Init()
    {
        GeneratePath();
        pathView.DrawPath(path);
    }

    public Vector2 GetPosition(int index)
    {
        return path[index];
    }

    private Vector2[] GeneratePath()
    {
        path = new Vector2[vertexCount];

        var position = startPosition;
        noiseOffset = 0;

        for (int i = 0; i < path.Length; i++)
        {
            position.y = startPosition.y;
            var noise = Mathf.PerlinNoise1D(noiseOffset);
            noiseOffset += noiseIncrement;

            position += new Vector2(horizontalSegmentLength, verticalSegmentLength * noise);
            path[i] = position;
        }

        return path;
    }
}