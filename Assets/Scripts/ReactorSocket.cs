using UnityEngine;

public class ReactorSocket : MonoBehaviour
{
    public bool isFilled = false;
    public GameObject coreVisual;

    private void Start()
    {
        if (coreVisual != null)
        {
            coreVisual.SetActive(false);
        }
    }

    public void TryInstallCore()
    {
        if (isFilled) return;

        if (MissionManager.Instance == null)
        {
            Debug.LogWarning("ReactorSocket: No MissionManager instance found.");
            return;
        }

        if (!MissionManager.Instance.CanInstallCore())
        {
            Debug.Log("ReactorSocket: Cannot install core yet. Carrying: " +
                      (MissionManager.Instance != null && MissionManager.Instance.isCarryingCore));
            return;
        }

        isFilled = true;

        if (coreVisual != null)
        {
            coreVisual.SetActive(true);
        }

        MissionManager.Instance.OnCoreInstalled();

        Debug.Log("Core installed into socket: " + gameObject.name);
    }
}
