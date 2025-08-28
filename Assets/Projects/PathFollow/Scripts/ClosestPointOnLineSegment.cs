using UnityEngine;

public class ClosestPointOnLineSegment : MonoBehaviour
{
    public Vector2 segmentStart;
    public Vector2 segmentEnd = new(10, 0);

    public Vector2 mousePos;

    public float projectionLength;

    private void Update()
    {
        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (Input.GetMouseButtonDown(0))
        {
            segmentEnd = mousePos;
        }
    }

    private Vector2 GetClosestPointOnSegment(Vector2 point, Vector2 segmentStart, Vector2 segmentEnd)
    {
        var a = point - segmentStart;
        var b = segmentEnd - segmentStart;

        var bSqrMagnitude = b.sqrMagnitude;

        if (bSqrMagnitude == 0)
        {
            return segmentStart;
        }

        var t = Vector2.Dot(a, b) / bSqrMagnitude;
        t = Mathf.Clamp01(t);

        var projVector = segmentStart + b * t;

        return projVector;
    }

    private void OnDrawGizmosSelected()
    {
        var projVector = GetClosestPointOnSegment(mousePos, segmentStart, segmentEnd);
        projectionLength = projVector.magnitude;

        Gizmos.color = Color.green;
        Gizmos.DrawLine(segmentStart, mousePos);
        Gizmos.DrawLine(segmentStart, segmentEnd);

        Gizmos.color = Color.red;
        Gizmos.DrawLine(segmentStart, segmentStart + projVector);
        Gizmos.DrawLine(mousePos, segmentStart + projVector);
    }
}