using UnityEngine;

/// <summary>
/// 演示Transform组件的各种操作
/// Transform控制物体的位置、旋转和缩放
/// </summary>
public class TransformDemo : MonoBehaviour
{
    public Transform target;
    public float rotateSpeed = 50f;

    void Start()
    {
        // 1. 设置位置
        transform.position = new Vector3(0, 0, 0);

        // 2. 本地位置（相对于父物体）
        transform.localPosition = new Vector3(1, 2, 3);

        // 3. 移动操作
        transform.Translate(Vector3.forward * Time.deltaTime); // 向当前前方移动
        transform.Translate(Vector3.right * 5f, Space.World); // 向世界坐标右方移动5米

        // 4. 旋转
        transform.Rotate(0, rotateSpeed * Time.deltaTime, 0); // Y轴旋转

        // 5. 绕点旋转
        if (target != null)
        {
            transform.RotateAround(target.position, Vector3.up, 90f);
        }

        // 6. 缩放
        transform.localScale = new Vector3(2, 2, 2);

        // 7. 查找子物体
        Transform child = transform.Find("子物体名称");
        if (child != null)
        {
            Debug.Log("找到子物体: " + child.name);
        }

        // 8. 获取世界坐标
        Vector3 worldPos = transform.TransformPoint(Vector3.zero);
        Debug.Log("世界坐标: " + worldPos);
    }

    void Update()
    {
        // 平滑移动到目标位置
        if (target != null)
        {
            transform.position = Vector3.Lerp(transform.position, target.position, Time.deltaTime * 2f);
        }

        // 面向目标
        // transform.LookAt(target);
    }
}
