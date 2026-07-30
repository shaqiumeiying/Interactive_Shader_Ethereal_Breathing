using UnityEngine;
using UnityEngine.Audio;

public class TreeGazeController : MonoBehaviour
{
    [Header("Settings")]
    public GameObject leafEffectPrefab; // 拖入刚才做的粒子 Prefab
    public float triggerCooldown = 3.0f; // 几秒触发一次？
    public string targetTag = "Tree";    // 目标的标签

    [Header("Raycast Settings")]
    public float maxDistance = 20.0f;    // 看多远能触发？
    public LayerMask layerMask;          // 优化用，只检测特定层（默认 Everything）

    public AudioClip windClip;

    // 内部计时器
    private float lastTriggerTime = -100f;
    private AudioSource audioSource;

    void Start()
    {
        // 动态添加一个 AudioSource，防止手动挂载麻烦
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false; // 我们手动随机截取一段播放，不需要全局循环
    }



    void Update()
    {
        // 1. 获取视线射线
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;

        // 2. 发射射线检测
        if (Physics.Raycast(ray, out hit, maxDistance, layerMask))
        {
            // 3. 检查看的是不是“树”
            if (hit.collider.CompareTag(targetTag))
            {
                // 4. 检查冷却时间 (Cooldown)
                if (Time.time > lastTriggerTime + triggerCooldown)
                {
                    SpawnEffect(hit.point, hit.normal);
                    audioSource.PlayOneShot(windClip);
                    lastTriggerTime = Time.time; // 重置计时器
                }
            }
            else
            {
                // 如果看的不是树（比如看地上了），稍微重置一下？
                // 这里的逻辑看你需求：
                // 选项 A：目光移开再移回来，可以立刻触发 -> 不需要改代码
                // 选项 B：目光必须持续盯着 -> 现在的代码就是持续盯着每隔 3秒 触发一次
            }
        }
    }

    void SpawnEffect(Vector3 position, Vector3 normal)
    {
        if (leafEffectPrefab != null)
        {
            // 在注视点生成特效
            // Quaternion.LookRotation(normal) 会让特效沿着表面法线喷射（比如从树皮垂直炸出来）
            GameObject fx = Instantiate(leafEffectPrefab, position, Quaternion.LookRotation(normal));

            // 5秒后自动销毁这个特效物体，防止场景里垃圾太多
            Destroy(fx, 5.0f);
        }
    }

    
}