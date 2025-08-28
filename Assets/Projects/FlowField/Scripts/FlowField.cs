using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

public class FlowField : MonoBehaviour
{
    [SerializeField] private Transform moverPrefab;
    [SerializeField] private float trailActivationTime;
    [SerializeField] private int moversCount;
    [SerializeField] private float mapSize;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float scale;
    [SerializeField] private float zOffsetIncrement;
    private float zOffset;

    private Mover[] movers;

    private void Awake()
    {
        movers = new Mover[moversCount];

        for (int i = 0; i < moversCount; i++)
        {
            var pos = GetRandomPosition();
            var moverTransform = Instantiate(moverPrefab, pos, Quaternion.identity);
            movers[i] = new Mover(moverTransform);
        }
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        for (int i = 0; i < movers.Length; i++)
        {
            var curOffset = movers[i].Position;
            curOffset.z += zOffset;

            var n = noise.snoise(curOffset * scale);
            var dir = DicretionFromAngle(n);

            movers[i].Position += moveSpeed * Time.deltaTime * dir;

            if (!IsOnScreen(movers[i].Position))
            {
                var pos = GetRandomPosition();
                movers[i].Position = pos;
                movers[i].ClearTrail();
            }

            SetMoverColor(i);
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            zOffset += 300;
        }
        zOffset += zOffsetIncrement;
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

    private Vector3 GetRandomPosition()
    {
        var pos = new Vector3(Random.Range(-mapSize, mapSize / 2), Random.Range(-mapSize, mapSize), 0);

        return pos;
    }

    private bool IsOnScreen(Vector2 position)
    {
        return position.x > -mapSize && position.x < mapSize && position.y > -mapSize && position.y < mapSize;
    }

    private void SetMoverColor(int i)
    {
        var hue = math.remap(-mapSize, mapSize, 0, 1, movers[i].Position.x);
        movers[i].SetColor(Color.HSVToRGB(hue, 1, 1));
    }
}

public struct Mover
{
    private Transform transform;
    private SpriteRenderer sr;
    private TrailRenderer trail;

    public Vector3 Position
    {
        get => transform.position;
        set => transform.position = value;
    }

    public Mover(Transform transform)
    {
        this.transform = transform;
        sr = transform.GetComponent<SpriteRenderer>();
        trail = transform.GetComponent<TrailRenderer>();
    }

    public void SetColor(Color color)
    {
        sr.color = color;
    }

    public void ClearTrail()
    {
        trail.Clear();
    }
}