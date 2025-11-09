using UnityEngine;
using Unity.Cinemachine;
using Cysharp.Threading.Tasks;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    [Header("Shake Settings")]
    [SerializeField] private float defaultShakeAmplitude = 1.5f;
    [SerializeField] private float defaultShakeFrequency = 2f;

    private CinemachineBasicMultiChannelPerlin[] perlinComponents;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        InitializePerlinComponents();
    }

    private void InitializePerlinComponents()
    {
        var cameras = FindObjectsOfType<CinemachineCamera>();
        perlinComponents = new CinemachineBasicMultiChannelPerlin[cameras.Length];

        for (int i = 0; i < cameras.Length; i++)
        {
            var perlin = cameras[i].GetComponent<CinemachineBasicMultiChannelPerlin>();

            if (perlin == null)
            {
                perlin = cameras[i].gameObject.AddComponent<CinemachineBasicMultiChannelPerlin>();
            }

            perlinComponents[i] = perlin;

            // Initialize to no shake
            perlin.AmplitudeGain = 0f;
            perlin.FrequencyGain = 0f;
        }

        Debug.Log($"Initialized {perlinComponents.Length} camera shake components");
    }

    public void ShakeCamera(float amplitude, float frequency, float duration)
    {
        ShakeCameraAsync(amplitude, frequency, duration).Forget();
    }

    public void ShakeCamera(float duration)
    {
        ShakeCameraAsync(defaultShakeAmplitude, defaultShakeFrequency, duration).Forget();
    }

    private async UniTaskVoid ShakeCameraAsync(float amplitude, float frequency, float duration)
    {
        foreach (var perlin in perlinComponents)
        {
            if (perlin != null)
            {
                perlin.AmplitudeGain = amplitude;
                perlin.FrequencyGain = frequency;
            }
        }

        await UniTask.Delay((int)(duration * 1000));

        StopShake();
    }

    public void StopShake()
    {
        foreach (var perlin in perlinComponents)
        {
            if (perlin != null)
            {
                perlin.AmplitudeGain = 0f;
                perlin.FrequencyGain = 0f;
            }
        }
    }

    public void ImpactShake()
    {
        ShakeCamera(1.2f, 2.5f, 0.3f);
    }

    public void ExplosionShake()
    {
        ShakeCamera(2.5f, 3f, 0.5f);
    }

    public void LandingShake()
    {
        ShakeCamera(0.8f, 2f, 0.2f);
    }
}