using UnityEngine;

public class GazeVisualizer : MonoBehaviour
{
    [Header("Components")]
    public LineRenderer lineRenderer;
    public Transform cursorObject; // 那个小球

    [Header("Settings")]
    public float maxDistance = 20.0f;
    public string targetTag = "Tree"; // 目标标签
    public LayerMask layerMask;       // 检测层级

    [Header("Colors")]
    public Color normalColor = Color.red;   // 平时颜色
    public Color hitColor = Color.green;    // 打中树的颜色

    void Start()
    {
        // 自动找组件，省得你拖（如果你挂在同一个物体上）
        if (lineRenderer == null) lineRenderer = GetComponent<LineRenderer>();

        // 初始化 LineRenderer 只有两个点：起点和终点
        if (lineRenderer != null) lineRenderer.positionCount = 2;
    }

    void Update()
    {
        // 1. 获取头部位置和方向
        Vector3 origin = Camera.main.transform.position;
        Vector3 direction = Camera.main.transform.forward;

        // 射线检测
        Ray ray = new Ray(origin, direction);
        RaycastHit hit;

        // 默认终点（如果没有打中任何东西，射线射向远方）
        Vector3 endPosition = origin + (direction * maxDistance);
        bool isHitTree = false;

        if (Physics.Raycast(ray, out hit, maxDistance, layerMask))
        {
            // 更新终点为实际击中点
            endPosition = hit.point;

            // 移动光标球到击中点
            if (cursorObject != null)
            {
                cursorObject.gameObject.SetActive(true);
                cursorObject.position = hit.point;
                // 让光标贴合表面方向 (可选)
                cursorObject.rotation = Quaternion.LookRotation(hit.normal);
            }

            // 判断是不是树
            if (hit.collider.CompareTag(targetTag))
            {
                isHitTree = true;
            }
        }
        else
        {
            // 没打中东西，隐藏光标
            if (cursorObject != null) cursorObject.gameObject.SetActive(false);
        }

        // 2. 更新画线 (Game View)
        if (lineRenderer != null)
        {
            lineRenderer.SetPosition(0, origin + (direction * 0.1f)); // 起点稍微往下一点，别挡眼睛
            lineRenderer.SetPosition(1, endPosition);

            // 变色逻辑
            Color targetColor = isHitTree ? hitColor : normalColor;
            lineRenderer.startColor = targetColor;
            lineRenderer.endColor = targetColor;
        }
    }

    // 3. 编辑器辅助线 (Scene View Only)
    // 就算不点 Play，只要选中这个物体，你也能在 Scene 窗口看到射线！
    void OnDrawGizmos()
    {
        if (Camera.main == null) return;

        Gizmos.color = Color.yellow;
        Vector3 origin = Camera.main.transform.position;
        Vector3 direction = Camera.main.transform.forward;

        // 简单画一条线，方便你在不运行游戏时调整
        Gizmos.DrawLine(origin, origin + direction * maxDistance);
    }
}