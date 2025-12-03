using UnityEngine;

public class ChangeLayerTrigger : MonoBehaviour
{
    public int targetLayer;
    private LayerManager layerManager;
    public void Awake()
    {
        layerManager = FindFirstObjectByType<LayerManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.TryGetComponent<PlayerController>(out PlayerController playerController))
            {
                playerController.layer = targetLayer;
            }

            layerManager.ChangeCurrentLayer(targetLayer);
        }
    }
}