using UnityEngine;

[RequireComponent(typeof(Collider))]
public class DoorAutoSlide : MonoBehaviour
{
    [Header("Door Setup")]
    public Transform doorPanel;
    public Vector3 openOffset = new Vector3(0f, 2f, 0f);
    public float openCloseSpeed = 3f;

    private Vector3 closedPosition;
    private Vector3 openPosition;
    private bool playerInside = false;

    private void Reset()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void Start()
    {
        if (doorPanel == null)
        {
            Debug.LogWarning("DoorAutoSlide: No doorPanel assigned on " + name);
            enabled = false;
            return;
        }

        closedPosition = doorPanel.position;
        openPosition = closedPosition + openOffset;
    }

    private void Update()
    {
        if (doorPanel == null) return;

        Vector3 target = playerInside ? openPosition : closedPosition;
        doorPanel.position = Vector3.Lerp(doorPanel.position, target, Time.deltaTime * openCloseSpeed);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
        }
    }
}
