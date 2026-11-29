using System;
using UnityEngine;

public class StandSoundLocator : MonoBehaviour
{
    [SerializeField] Transform destination0Emisor0 = null;
    [SerializeField] Transform destination0Emisor1 = null;
    [SerializeField] Transform destination1Emisor0 = null;
    [SerializeField] Transform destination1Emisor1 = null;

    [SerializeField] Transform source0 = null;
    [SerializeField] Transform source1 = null;

    [SerializeField] Transform vertex = null;
    [SerializeField] Transform emisor0 = null;
    [SerializeField] Transform emisor1 = null;
    [SerializeField] AnimationCurve projectionRemap = null;

    [SerializeField] private float distanceBias = 1.0f;
    [SerializeField] private float distancePower = 2.0f;

    double area = 0.0;

    static double Area(Vector3 v0, Vector3 v1, Vector3 v2)
    {
        double a = (v1 - v0).magnitude;
        double b = (v2 - v1).magnitude;
        double c = (v0 - v2).magnitude;
        double s = (a + b + c) * 0.5;
        return Math.Sqrt(s * (s - a) * (s - b) * (s - c));
    }

    static double Project01(Vector3 v0, Vector3 v1, Vector3 point)
    {
        Vector3 d = v1 - v0;
        return Vector3.Dot(d, point - v0) / Vector3.Dot(d, d);
    }

    void Start()
    {
        area = Area(vertex.position, emisor0.position, emisor1.position);
    }

    Vector3 PositionPreserveArea(Vector3 destination0, Vector3 destination1, double t, double area, Vector3 vertex, out double b, out Vector3 d)
    {
        d = destination1 - destination0;
        double distance = (
            (vertex - destination0)
            - (d *  (float)Project01(destination0, destination1, vertex))
        ).magnitude;
        // a = b * h / 2
        // 2 * a / h = b
        double modulatedDistance = Mathf.Pow((float)distance + distanceBias, distancePower);
        b = 2.0 * area / modulatedDistance;

        return Vector3.LerpUnclamped(destination0, destination1, Mathf.Clamp((float)t, -1.0f, 1.0f));
    }

    void Update()
    {
        double t = Project01(source0.position, source1.position, vertex.position);
        
        Vector3 d;
        double b;
        if (t >= 0)
        {
            double s = projectionRemap.Evaluate((float)t);
            Vector3 position0 = PositionPreserveArea(
                destination0Emisor0.position, destination1Emisor0.position, s, area, vertex.position, out b, out d
            );

            emisor0.position = position0;
            emisor1.position = emisor0.position - (float)b * d.normalized;
        }
        else
        {
            double s = projectionRemap.Evaluate((float)(-t));
            Vector3 position1 = PositionPreserveArea(
                destination0Emisor1.position, destination1Emisor1.position, s, area, vertex.position, out b, out d
            );
            emisor1.position = position1;
            emisor0.position = emisor1.position - (float)b * d.normalized;
        }
    }

    // draw triangle border and 45 degree lines inside it up to the other side of the triangle
    void DrawGizmosAreaTriangle(Vector3 v0, Vector3 v1, Vector3 v2, Color color, double separation)
    {
        if (separation <= 0.0 || double.IsNaN(separation) || double.IsInfinity(separation))
            return;

        Gizmos.color = color;
        Gizmos.DrawLine(v0, v1);
        Gizmos.DrawLine(v1, v2);
        Gizmos.DrawLine(v2, v0);

        Vector3 lineNormal = new Vector3(1f, -1f, 0f).normalized;
        float projection0 = Vector3.Dot(v0, lineNormal);
        float projection1 = Vector3.Dot(v1, lineNormal);
        float projection2 = Vector3.Dot(v2, lineNormal);
        float minimumProjection = Mathf.Min(projection0, projection1, projection2);
        float maximumProjection = Mathf.Max(projection0, projection1, projection2);

        for (double projection = minimumProjection + separation;
             projection < maximumProjection;
             projection += separation)
        {
            if (TryGetTriangleLineSegment(v0, v1, v2, lineNormal, (float)projection, out Vector3 start, out Vector3 end))
                Gizmos.DrawLine(start, end);
        }
    }

    static bool TryGetTriangleLineSegment(
        Vector3 v0,
        Vector3 v1,
        Vector3 v2,
        Vector3 lineNormal,
        float projection,
        out Vector3 start,
        out Vector3 end)
    {
        const float epsilon = 0.00001f;
        Vector3[] vertices = { v0, v1, v2 };
        Vector3[] intersections = new Vector3[3];
        int intersectionCount = 0;

        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 current = vertices[i];
            Vector3 next = vertices[(i + 1) % vertices.Length];
            float currentDistance = Vector3.Dot(current, lineNormal) - projection;
            float nextDistance = Vector3.Dot(next, lineNormal) - projection;

            if (Mathf.Abs(currentDistance) <= epsilon)
                AddUniqueIntersection(intersections, ref intersectionCount, current, epsilon);

            if ((currentDistance < -epsilon && nextDistance > epsilon)
                || (currentDistance > epsilon && nextDistance < -epsilon))
            {
                float t = currentDistance / (currentDistance - nextDistance);
                AddUniqueIntersection(intersections, ref intersectionCount, Vector3.Lerp(current, next, t), epsilon);
            }
        }

        if (intersectionCount < 2)
        {
            start = default;
            end = default;
            return false;
        }

        start = intersections[0];
        end = intersections[1];
        return true;
    }

    static void AddUniqueIntersection(Vector3[] intersections, ref int count, Vector3 point, float epsilon)
    {
        for (int i = 0; i < count; i++)
        {
            if ((intersections[i] - point).sqrMagnitude <= epsilon * epsilon)
                return;
        }

        if (count < intersections.Length)
            intersections[count++] = point;
    }

    void OnDrawGizmosSelected()
    {
        if (vertex == null || emisor0 == null || emisor1 == null)
            return;

        DrawGizmosAreaTriangle(vertex.position, emisor0.position, emisor1.position, Color.yellow, 0.5);
    }
}
