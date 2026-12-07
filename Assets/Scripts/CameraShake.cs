using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [Header("Unstable (continuous) shake")]
    public float unstablePositionIntensity = 0.05f;
    public float unstableNoiseFrequency = 10f;

    [Header("One-shot shake")]
    public float defaultOneShotIntensity = 0.25f;
    public float defaultOneShotDuration = 0.5f;

    private bool unstableActive = false;

    private float oneShotTimer = 0f;
    private float oneShotDuration = 0f;
    private float oneShotIntensity = 0f;

    private Vector3 originalLocalPosition;

    private void Awake()
    {
        originalLocalPosition = transform.localPosition;
    }

    private void LateUpdate()
    {
        Vector3 offset = Vector3.zero;

        if (unstableActive && unstablePositionIntensity > 0f)
        {
            float t = Time.time * unstableNoiseFrequency;
            float noiseX = (Mathf.PerlinNoise(t, 0f) - 0.5f) * 2f;
            float noiseY = (Mathf.PerlinNoise(0f, t) - 0.5f) * 2f;

            offset += new Vector3(noiseX, noiseY, 0f) * unstablePositionIntensity;
        }

        if (oneShotTimer > 0f && oneShotIntensity > 0f)
        {
            oneShotTimer -= Time.deltaTime;

            float timeRatio = Mathf.Clamp01(oneShotTimer / oneShotDuration);
            float currentIntensity = oneShotIntensity * timeRatio;

            offset += Random.insideUnitSphere * currentIntensity;
        }

        transform.localPosition = originalLocalPosition + offset;

        if (!unstableActive && oneShotTimer <= 0f)
        {
            transform.localPosition = originalLocalPosition;
        }
    }

    public void SetUnstableShake(bool active)
    {
        unstableActive = active;

        if (!unstableActive && oneShotTimer <= 0f)
        {
            transform.localPosition = originalLocalPosition;
        }
    }

    public void PlayOneShot(float intensity, float duration)
    {
        oneShotIntensity = Mathf.Max(0f, intensity);
        oneShotDuration = Mathf.Max(0.01f, duration);
        oneShotTimer = oneShotDuration;
    }

    public void PlayOneShot()
    {
        PlayOneShot(defaultOneShotIntensity, defaultOneShotDuration);
    }
}
