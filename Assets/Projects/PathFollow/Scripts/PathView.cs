using UnityEngine;

public class PathView : MonoBehaviour
{
    [SerializeField] private LineRenderer lr;

    public void DrawPath(Vector2[] path)
    {
        lr.positionCount = path.Length;

        for (int i = 0; i < path.Length; i++)
        {
            Vector3 pos = path[i];
            lr.SetPosition(i, pos);
        }
    }
}