using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

public class Star : MonoBehaviour
{
    private SpriteRenderer sr;
    private LineRenderer lr;

    public Vector3 pos;

    private Vector3 prevPos;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        lr = GetComponent<LineRenderer>();
    }

    public void Init(float mapSize)
    {
        pos.x = Random.Range(-mapSize / 2, mapSize / 2);
        pos.y = Random.Range(-mapSize / 2, mapSize / 2);
        pos.z = Random.Range(0, mapSize);

        transform.position = CalculatePosition(mapSize);
        SetTrail(Vector3.zero);
    }

    public void UpdateStar(float acc, float mapSize)
    {
        var newPos = CalculatePosition(mapSize);

        prevPos = transform.position;
        transform.position = newPos;

        pos.z -= acc;

        SetTrail(prevPos);
    }

    public void UpdateAplhaAndSize(float mapSize)
    {
        var scale = math.remap(0, mapSize, 0.15f, 0.05f, pos.z);
        transform.localScale = Vector3.one * scale;

        var color = sr.color;
        color.a = math.remap(0, mapSize, 1, 0, pos.z);
        sr.color = color;
    }

    public bool IsOnScreen()
    {
        return pos.z > 0;
    }

    private Vector3 CalculatePosition(float mapSize)
    {
        var sx = math.remap(0, 1, 0, mapSize, pos.x / pos.z);
        var sy = math.remap(0, 1, 0, mapSize, pos.y / pos.z);

        return new Vector3(sx, sy, 0);
    }

    private void SetTrail(Vector3 pos)
    {
        lr.SetPosition(1, -pos);
    }
}