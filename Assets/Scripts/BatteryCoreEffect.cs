using UnityEngine;

public class BatteryCoreEffect : MonoBehaviour
{
    [Header("State")]
    public bool powered = false;

    [Header("Visuals")]
    public float rotationSpeed = 45f;

    public Renderer targetRenderer;
    public Material unpoweredMaterial;
    public Material poweredMaterial;

    private void Start()
    {
        if (targetRenderer == null)
        {
            targetRenderer = GetComponentInChildren<Renderer>();
        }

        ApplyMaterial();
    }

    private void Update()
    {
        if (powered)
        {
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
        }
    }

    public void SetPowered(bool value)
    {
        powered = value;
        ApplyMaterial();
    }

    private void ApplyMaterial()
    {
        if (targetRenderer == null) return;
        if (unpoweredMaterial == null) return;
        if (poweredMaterial == null) return;

        targetRenderer.material = powered ? poweredMaterial : unpoweredMaterial;
    }
}
