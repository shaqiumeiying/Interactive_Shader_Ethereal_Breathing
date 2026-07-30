using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager instance;

    [Header("Audio Settings")]
    public AudioClip bgmClip;
    [Range(0f, 1f)]
    public float volume = 0.5f;

    private AudioSource audioSource;

    void Awake()
    {
        // 1. 确保只有一个 MusicManager (Singleton 模式)
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // 切换场景时不销毁音乐
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // 2. 配置 AudioSource
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = bgmClip;
        audioSource.loop = true;      // 核心：开启循环
        audioSource.volume = volume;
        audioSource.playOnAwake = true;

        audioSource.Play();
    }
}