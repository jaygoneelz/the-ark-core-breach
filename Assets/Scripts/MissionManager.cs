using UnityEngine;
using TMPro;

public class MissionManager : MonoBehaviour
{
    public static MissionManager Instance { get; private set; }

    [Header("Mission Settings")]
    public int totalCoresRequired = 4;

    [Header("Runtime State (debug)")]
    public int collectedCores = 0;
    public int installedCores = 0;
    public bool isCarryingCore = false;

    [Header("UI")]
    public TextMeshProUGUI objectiveText;

    private enum MissionStage
    {
        GoToReactor,
        FetchAndInstallCores,
        Completed
    }

    private MissionStage currentStage = MissionStage.GoToReactor;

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
        UpdateObjectiveText("⚠ REACTOR UNSTABLE\nProceed to the reactor chamber to assess damage.");
    }

    public void OnPlayerEnteredReactorRoom()
    {
        if (currentStage != MissionStage.GoToReactor) return;

        currentStage = MissionStage.FetchAndInstallCores;

        UpdateObjectiveText(
            "Backup power cores are missing.\n" +
            "Locate the Supply Room, pick up a core and bring it back to any empty reactor socket.\n" +
            "You can carry only ONE core at a time."
        );
    }

    public bool CanPickupCore()
    {
        if (currentStage == MissionStage.Completed) return false;
        return !isCarryingCore && collectedCores < totalCoresRequired;
    }

    public void OnCoreCollected()
    {
        isCarryingCore = true;

        collectedCores++;
        collectedCores = Mathf.Clamp(collectedCores, 0, totalCoresRequired);

        UpdateObjectiveText(
            $"Core acquired ({collectedCores}/{totalCoresRequired}).\n" +
            "Return to the reactor chamber and install it into any empty socket."
        );
    }

    public bool CanInstallCore()
    {
        if (currentStage != MissionStage.FetchAndInstallCores) return false;
        return isCarryingCore && installedCores < totalCoresRequired;
    }

    public void OnCoreInstalled()
    {
        if (!CanInstallCore()) return;

        installedCores++;
        installedCores = Mathf.Clamp(installedCores, 0, totalCoresRequired);
        isCarryingCore = false;

        if (ReactorController.Instance != null)
        {
            ReactorController.Instance.OnNodeActivated();
        }

        if (installedCores >= totalCoresRequired)
        {
            currentStage = MissionStage.Completed;

            UpdateObjectiveText(
                "All cores installed.\n" +
                "Reactor stable. The station has been secured."
            );
        }
        else
        {
            int remaining = totalCoresRequired - installedCores;

            UpdateObjectiveText(
                $"Core installed ({installedCores}/{totalCoresRequired}).\n" +
                $"Return to the Supply Room and retrieve another core. {remaining} remaining."
            );
        }
    }

    private void UpdateObjectiveText(string message)
    {
        if (objectiveText != null)
        {
            objectiveText.text = message;
        }
    }
}
