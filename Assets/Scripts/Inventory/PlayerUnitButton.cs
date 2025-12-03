using UnityEngine;

public class PlayerUnitButton : MonoBehaviour
{
    public PlayerUnit playerUnit;
    [SerializeField] private Inventory inventory;
    [SerializeField] private InventoryUI inventoryUI;
    private UnityEngine.UI.Button button;

    private void Start()
    {
        button = GetComponent<UnityEngine.UI.Button>();
        button.onClick.AddListener(OnButtonClick);
    }

    private void OnButtonClick()
    {
        inventory.currentPlayerUnit = playerUnit;
        inventoryUI.UpdateInventoryUI(inventory);
        Debug.Log("Selected unit: " + playerUnit.unitData.unitName);
    }
}