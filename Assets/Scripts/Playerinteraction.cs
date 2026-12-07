using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction")]
    public Camera playerCamera;
    public float interactDistance = 4f;

    private void Update()
    {
        if (playerCamera == null) return;

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;

        Debug.DrawRay(ray.origin, ray.direction * interactDistance, Color.green);

        if (Physics.Raycast(ray, out hit, interactDistance))
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                PickupCore pickup = hit.collider.GetComponentInParent<PickupCore>();
                if (pickup != null)
                {
                    pickup.TryCollect();
                    return;
                }

                ReactorSocket socket = hit.collider.GetComponentInParent<ReactorSocket>();
                if (socket != null)
                {
                    socket.TryInstallCore();
                    return;
                }

                PowerNodeController node = hit.collider.GetComponentInParent<PowerNodeController>();
                if (node != null)
                {
                    node.ActivateNode();
                    return;
                }
            }
        }
    }
}
