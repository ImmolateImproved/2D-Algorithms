using System;
using UnityEngine;
using UnityEngine.UIElements;

public class CircleFlowFieldTest : MonoBehaviour
{
    public LineRenderer lr;
    public Transform circlePrefab;
    public Transform mover;
    public int resolution;
    public int width;
    public int height;
    public float maxRadius;

    private Vector2[,] field;

    private Vector2 mousePos;
    private Vector2 curDir;

    private void Awake()
    {
        field = new Vector2[(int)Mathf.Ceil(width / resolution), (int)Mathf.Ceil(height / resolution)];

        GenerateFlowField();
    }

    private void Update()
    {
        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        var dir = GetDirection(mousePos);
        curDir = dir;

        var moverDir = (Vector3)GetDirection(mover.position);
        Vector2 center = new Vector2(width / 2, height / 2);
        float distance = Vector2.Distance(mover.position, center);
        if (distance > maxRadius)
        {
            moverDir = center - (Vector2)mover.position;
        }

        mover.position += moverDir.normalized * Time.deltaTime;
    }

    private void OnDrawGizmos()
    {
        if (field == null) return;

        Gizmos.color = Color.red;
        for (int i = 0; i < field.GetLength(0); i++)
        {
            for (int j = 0; j < field.GetLength(1); j++)
            {
                var start = new Vector2(i * resolution, j * resolution);
                var end = start + field[i, j];
                Gizmos.DrawLine(start, end);
                Gizmos.DrawSphere(end, 0.1f);
            }
        }
    }

    private Vector2 GetDirection(Vector2 position)
    {
        int x = (int)(position.x / resolution);
        int y = (int)(position.y / resolution);

        // ѕроверка границ
        if (x < 0 || x >= field.GetLength(0) || y < 0 || y >= field.GetLength(1))
        {
            Vector2 center = new Vector2(width / 2, height / 2);

            return (center - position); // или любое другое значение по умолчанию
        }

        return field[x, y];
    }

    private void GenerateFlowField()
    {
        for (int i = 0; i < field.GetLength(0); i++)
        {
            for (int j = 0; j < field.GetLength(1); j++)
            {
                Vector2 position = new Vector2(i * resolution, j * resolution);
                Vector2 center = new Vector2(width / 2, height / 2);
                Vector2 direction = (position - center).normalized;
                float distance = Vector2.Distance(position, center);

                Instantiate(circlePrefab, position, Quaternion.identity);

                if (distance > maxRadius)
                {
                    // ≈сли мы за пределами максимального радиуса, направл€ем вектор в сторону центра
                    field[i, j] = -direction;
                }
                else
                {
                    // »наче, направл€ем вектор по окружности с небольшими искажени€ми
                    float angle = Mathf.Atan2(direction.y, direction.x) + Mathf.PI / 2;
                    float radius = distance;// + noise.Generate(position.x, position.y);

                    var point = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

                    field[i, j] = point;
                }
            }
        }
    }

}