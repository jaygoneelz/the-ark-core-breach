using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ReactorRoomTrigger : MonoBehaviour
{
    private void Reset()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && MissionManager.Instance != null)
        {
            MissionManager.Instance.OnPlayerEnteredReactorRoom();
        }
    }
}
