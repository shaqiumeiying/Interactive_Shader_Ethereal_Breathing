using UnityEngine;

public class BraveWindController : MonoBehaviour
{
    [Header("Microphone Settings")]
    public float sensitivity = 100.0f;
    public float dropOffSpeed = 1.5f; // small value for slow decay 

    [Header("Blow Detection (Advanced)")]
    // only if the loudness exceeds this threshold, we consider it a potential blow (not just background noise)
    public float activationThreshold = 0.15f;
    public float stabilityThreshold = 0.05f;

    // filter out short bursts of noise
    public float requiredBlowTime = 0.2f;

    [Header("Wind Settings")]
    public float minWind = 0.1f;
    public float maxWind = 2.5f;

    [Header("Audio Settings")]
    public AudioClip windClip;          // soft wind
    [Range(0f, 1f)]
    public float windVolume = 0.2f;     // weak volume to avoid overpowering other sounds
    [Range(0f, 1f)]
    public float playProbability = 0.7f; // probability to play wind sound when blowing is detected
    public float minPitch = 0.8f;       // slightly lower pitch for a softer feel
    public float maxPitch = 1.2f;

    // 内部变量
    private AudioClip micClip;
    private string deviceName;
    private float currentWindStrength = 0;
    private float targetWindStrength = 0;
    private float blowTimer = 0f; // timer

    private float[] recentVolumes = new float[12]; // store recent loudness values for stability analysis
    private int volIndex = 0;

    void Start()
    {
        if (Microphone.devices.Length > 0)
        {
            deviceName = Microphone.devices[0];
            micClip = Microphone.Start(deviceName, true, 10, 44100);
        }
    }

    void Update()
    {
        float rawLoudness = GetLoudnessFromMic() * sensitivity;

        // 1. store recent loudness for stability analysis
        AddToHistory(rawLoudness);

        // 2. check if current sound is a potential blow (loud and stable) or just random noise/speech
        bool potentialBlow = IsStableSound(rawLoudness);

        // 3. timer
        if (potentialBlow)
        {
            blowTimer += Time.deltaTime;
        }
        else
        {
            blowTimer = 0f; // if not blowing, reset timer immediately (more responsive)
        }

        // 4. only consider it a real blow if the timer exceeds the required blow time
        if (blowTimer > requiredBlowTime)
        {
            // clamp the wind strength based on the raw loudness
            targetWindStrength = Mathf.Clamp(rawLoudness, minWind, maxWind);
        }
        else
        {
            targetWindStrength = minWind;
        }

        currentWindStrength = Mathf.Lerp(currentWindStrength, targetWindStrength, Time.deltaTime * dropOffSpeed);

        // 5. global shader updates
        Vector3 horizontalWindDir = Camera.main.transform.forward;
        horizontalWindDir.y = 0;
        horizontalWindDir.Normalize();

        //mask out the Y component to get a horizontal direction for the wind
        Vector3 trueGazeDir = Camera.main.transform.forward;


        // position and direction for the wind shader
        Shader.SetGlobalVector("_BraveWindDirection", new Vector4(horizontalWindDir.x, 0, horizontalWindDir.z, 0));

        // position and direction for the gaze shader
        Shader.SetGlobalVector("_BraveGazeDirection", trueGazeDir);

        // player position for both shaders
        Shader.SetGlobalVector("_PlayerPosition", Camera.main.transform.position);

        Shader.SetGlobalFloat("_BraveWindStrength", currentWindStrength);
    }

    void AddToHistory(float val)
    {
        recentVolumes[volIndex] = val;
        volIndex = (volIndex + 1) % recentVolumes.Length;
    }

    bool IsStableSound(float currentVol)
    {
        if (currentVol < activationThreshold) return false;

        float sum = 0;
        foreach (float v in recentVolumes) sum += v;
        float avg = sum / recentVolumes.Length;

        float variance = 0;
        foreach (float v in recentVolumes) variance += Mathf.Pow(v - avg, 2);
        variance /= recentVolumes.Length;

        // variance below threshold
        return variance < stabilityThreshold;
    }

    float GetLoudnessFromMic()
    {
        if (micClip == null) return 0;
        int sampleWindow = 128;
        float[] waveData = new float[sampleWindow];
        int micPosition = Microphone.GetPosition(deviceName) - sampleWindow + 1;
        if (micPosition < 0) return 0;
        micClip.GetData(waveData, micPosition);
        float totalLoudness = 0;
        foreach (var sample in waveData) totalLoudness += Mathf.Abs(sample);
        return totalLoudness / sampleWindow;
    }
}