using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ReactorController : MonoBehaviour
{
    public static ReactorController Instance { get; private set; }

    [Header("Reactor Settings")]
    public int totalNodes = 4;
    public float powerPerNode = 25f;

    [Header("UI")]
    public Slider reactorPowerSlider;
    public TextMeshProUGUI nodeCountText;
    public GameObject winPanel;

    [Header("Lighting & Audio")]
    public Light[] unstableLights;
    public Light[] stableLights;
    public AudioSource alarmLoop;
    public AudioSource reactorHumLoop;

    [Header("Battery Cores")]
    public BatteryCoreEffect[] batteryCores;

    [Header("Camera Shake")]
    public CameraShake cameraShake;
    public float finalShakeIntensity = 0.3f;
    public float finalShakeDuration = 0.6f;

    private int activatedNodes = 0;
    private float currentPower = 0f;
    private bool isStable = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (reactorPowerSlider != null)
        {
            reactorPowerSlider.minValue = 0f;
            reactorPowerSlider.maxValue = totalNodes * powerPerNode;
            reactorPowerSlider.value = 0f;
        }
        else
        {
            Debug.LogWarning("ReactorController: No reactorPowerSlider assigned.");
        }

        UpdateNodeText();

        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }

        ApplyUnstableState();
    }

    public void OnNodeActivated()
    {
        activatedNodes = Mathf.Clamp(activatedNodes + 1, 0, totalNodes);
        currentPower = Mathf.Clamp(currentPower + powerPerNode, 0f, totalNodes * powerPerNode);

        if (reactorPowerSlider != null)
        {
            reactorPowerSlider.value = currentPower;
        }

        UpdateNodeText();

        if (!isStable && activatedNodes >= totalNodes)
        {
            OnReactorStabilised();
        }
    }

    private void UpdateNodeText()
    {
        if (nodeCountText != null)
        {
            nodeCountText.text = $"Nodes activated: {activatedNodes} / {totalNodes}";
        }
    }

    private void OnReactorStabilised()
    {
        isStable = true;
        ApplyStableState();

        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }

        if (cameraShake != null)
        {
            cameraShake.SetUnstableShake(false);
            cameraShake.PlayOneShot(finalShakeIntensity, finalShakeDuration);
        }
    }

    private void ApplyUnstableState()
    {
        SetLightsEnabled(unstableLights, true);
        SetLightsEnabled(stableLights, false);

        if (alarmLoop != null && !alarmLoop.isPlaying)
        {
            alarmLoop.Play();
        }

        if (reactorHumLoop != null)
        {
            reactorHumLoop.Stop();
        }

        if (batteryCores != null)
        {
            foreach (var battery in batteryCores)
            {
                if (battery != null) battery.SetPowered(false);
            }
        }

        if (cameraShake != null)
        {
            cameraShake.SetUnstableShake(true);
        }
    }

    private void ApplyStableState()
    {
        SetLightsEnabled(unstableLights, false);
        SetLightsEnabled(stableLights, true);

        if (alarmLoop != null)
        {
            alarmLoop.Stop();
        }

        if (reactorHumLoop != null && !reactorHumLoop.isPlaying)
        {
            reactorHumLoop.Play();
        }

        if (batteryCores != null)
        {
            foreach (var battery in batteryCores)
            {
                if (battery != null) battery.SetPowered(true);
            }
        }

        if (cameraShake != null)
        {
            cameraShake.SetUnstableShake(false);
        }
    }

    private void SetLightsEnabled(Light[] lights, bool enabled)
    {
        if (lights == null) return;

        foreach (var light in lights)
        {
            if (light != null)
            {
                light.enabled = enabled;
            }
        }
    }
}
