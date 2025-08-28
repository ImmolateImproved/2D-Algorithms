using UnityEngine;

public class PathFollow : MonoBehaviour
{
    [SerializeField] PathGenerator path;
    private Mover mover;
    private MoverView moverView;

    [SerializeField] private float lookAheadCoef;
    [SerializeField] private float pathRadius;

    private int lineSegment;

    private Vector2 seekTarget;

    private void Awake()
    {
        mover = GetComponent<Mover>();
        moverView = GetComponent<MoverView>();

        path.Init();

        transform.position = path.GetPosition(0);
    }

    private void Update()
    {
        DoStuff();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(seekTarget, 0.25f);
    }

    private void DoStuff()
    {
        ChangeLineSegment();

        var closestPoint = GetClosestPoint(transform.position, lineSegment);
        seekTarget = GetSeekTarget(closestPoint);

        var distance = Vector3.Distance(transform.position, seekTarget);

        if (distance > pathRadius)
        {
            mover.Seek(seekTarget);
        }
        moverView.ChangeColor(distance < pathRadius);
    }

    private Vector2 GetSeekTarget(Vector2 positionOnLine)
    {
        var pathDir = path.GetPosition((lineSegment + 1) % path.PositionCount) - path.GetPosition(lineSegment);
        var seekTarget = positionOnLine + pathDir.normalized * lookAheadCoef;

        return seekTarget;
    }

    private void ChangeLineSegment()
    {
        var nextLineSegment = (lineSegment + 1) % path.PositionCount;
        var dist = Vector3.Distance(seekTarget, path.GetPosition(nextLineSegment));

        if (dist < 0.1f)
        {
            lineSegment = nextLineSegment;
        }
    }

    private Vector2 GetClosestPoint(Vector2 position, int pathIndex)
    {
        var firstPosition = path.GetPosition(pathIndex);
        var nextPoint = path.GetPosition((pathIndex + 1) % path.PositionCount);

        var pathDir = nextPoint - firstPosition;
        var dirToMover = position - firstPosition;

        var pathDirNorm = pathDir.normalized;

        var dot = Vector3.Dot(dirToMover, pathDirNorm);
        dot = Mathf.Clamp(dot, 0, pathDir.magnitude);

        var projection = firstPosition + pathDirNorm * dot;

        return projection;
    }

    private Vector2 GetClosestPoint(Vector3 position)
    {
        var closestPoint = Vector2.zero;
        var minDist = float.MaxValue;

        for (int i = 0; i < path.PositionCount - 1; i++)
        {
            var projection = GetClosestPoint(position, i);

            var dist = Vector3.Distance(projection, position);

            if (dist < minDist)
            {
                minDist = dist;
                closestPoint = projection;
            }
        }

        return closestPoint;
    }
}