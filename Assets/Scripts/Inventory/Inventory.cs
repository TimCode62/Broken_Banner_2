using UnityEngine;

public class Inventory : MonoBehaviour {
    public ItemStackData[] itemStacks = new ItemStackData[12];
    [SerializeField] private InventoryUI inventoryUI;
    public PlayerUnit currentPlayerUnit;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab)) {
            Debug.Log("Inventory contents:");
            toggleInventory();
        }
    }

    private void toggleInventory()
    {
        inventoryUI.gameObject.SetActive(!inventoryUI.gameObject.activeSelf);
        if (inventoryUI.gameObject.activeSelf && currentPlayerUnit != null)
        {
            inventoryUI.UpdateInventoryUI(this);
        }
    }
}