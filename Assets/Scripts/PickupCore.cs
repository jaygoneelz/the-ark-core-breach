using UnityEngine;

public class PickupCore : MonoBehaviour
{
    public bool collected = false;

    public void TryCollect()
    {
        if (collected) return;

        if (MissionManager.Instance == null)
        {
            Debug.LogWarning("PickupCore: No MissionManager instance found.");
            return;
        }

        if (!MissionManager.Instance.CanPickupCore())
        {
            Debug.Log("PickupCore: Cannot pick up core right now (already carrying one or all collected).");
            return;
        }

        collected = true;
        MissionManager.Instance.OnCoreCollected();

        gameObject.SetActive(false);

        Debug.Log("Core collected: " + gameObject.name);
    }
}
