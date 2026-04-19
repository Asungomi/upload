using UnityEngine;

public class DragArrow : MonoBehaviour
{
    private LineRenderer lineRenderer;
    private Transform startPoint;

    [SerializeField] private int segmentCount = 20;   // 曲线精细度
    [SerializeField] private float curveHeight = 2f;  // 弯曲高度

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = segmentCount;
    }

    public void SetStartPoint(Transform point)
    {
        startPoint = point;
    }

    private void Update()
    {
        if (startPoint == null) return;

        float distance = Mathf.Abs(Camera.main.transform.position.z - startPoint.position.z);

        Vector3 screenPos = new Vector3(Input.mousePosition.x, Input.mousePosition.y, distance);
        Vector3 endPoint = Camera.main.ScreenToWorldPoint(screenPos);

        DrawBezier(startPoint.position, endPoint);
    }

    void DrawBezier(Vector3 start, Vector3 end)
    {
        // 控制点
        float dist = Vector3.Distance(start, end);
        Vector3 controlPoint = (start + end) / 2 + startPoint.up * (dist * 0.3f);

        for (int i = 0; i < segmentCount; i++)
        {
            float t = i / (float)(segmentCount - 1);

            Vector3 point =
                Mathf.Pow(1 - t, 2) * start +
                2 * (1 - t) * t * controlPoint +
                Mathf.Pow(t, 2) * end;

            lineRenderer.SetPosition(i, point);
        }
    }
}