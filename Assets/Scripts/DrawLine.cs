using UnityEngine;

public static class DrawLine
{
    public static void DrawBoxCast2D(Vector2 origin, Vector2 size, float angle, Vector2 direction, float distance, Color color, float duration = 0f)
    {
        direction = direction.normalized;
        Quaternion rotation = Quaternion.Euler(0, 0, angle);
        Vector2 halfSize = size * 0.5f;

        Vector2[] startCorners = new Vector2[4];
        startCorners[0] = origin + (Vector2)(rotation * new Vector2(-halfSize.x, halfSize.y));
        startCorners[1] = origin + (Vector2)(rotation * new Vector2(halfSize.x, halfSize.y));
        startCorners[2] = origin + (Vector2)(rotation * new Vector2(halfSize.x, -halfSize.y));
        startCorners[3] = origin + (Vector2)(rotation * new Vector2(-halfSize.x, -halfSize.y));

        Vector2[] endCorners = new Vector2[4];
        Vector2 displacement = direction * distance;
        for (int i = 0; i < 4; i++)
        {
            endCorners[i] = startCorners[i] + displacement;
        }

        for (int i = 0; i < 4; i++)
        {
            int next = (i + 1) % 4;
            Debug.DrawLine(startCorners[i], startCorners[next], color, duration);
            Debug.DrawLine(endCorners[i], endCorners[next], color, duration);
            Debug.DrawLine(startCorners[i], endCorners[i], color, duration);
        }
    }

    public static void DrawBox2D(Vector2 center, Vector2 size, float angle, Color color, float duration = 0f)
    {
        Quaternion rotation = Quaternion.Euler(0f, 0f, angle);
        Vector2 halfSize = size * 0.5f;

        Vector2[] corners =
        {
        center + (Vector2)(rotation * new Vector2(-halfSize.x,  halfSize.y)),
        center + (Vector2)(rotation * new Vector2( halfSize.x,  halfSize.y)),
        center + (Vector2)(rotation * new Vector2( halfSize.x, -halfSize.y)),
        center + (Vector2)(rotation * new Vector2(-halfSize.x, -halfSize.y))
    };

        for (int i = 0; i < corners.Length; i++)
            Debug.DrawLine(corners[i], corners[(i + 1) % corners.Length], color, duration);
    }
}
