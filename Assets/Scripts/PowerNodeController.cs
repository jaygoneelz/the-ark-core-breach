using UnityEngine;

public class PowerNodeController : MonoBehaviour
{
    public bool isActive = false;

    public void ActivateNode()
    {
        if (isActive) return;

        isActive = true;

        if (ReactorController.Instance != null)
        {
            ReactorController.Instance.OnNodeActivated();
        }

        Debug.Log("Power node activated: " + gameObject.name);
    }
}
