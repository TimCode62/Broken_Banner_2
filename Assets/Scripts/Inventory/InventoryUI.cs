using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public Slot[] slots = new Slot[18];

    void Start()
    {
        gameObject.SetActive(false);
    }

    public void UpdateInventoryUI(Inventory inventory)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (i < inventory.itemStacks.Length)
            {
                slots[i].AddItem(inventory.itemStacks[i]);
            }
            else
            {
                if (i >= inventory.itemStacks.Length)
                {
                    slots[i].AddItem(inventory.currentPlayerUnit.unitData.equipments[i - inventory.itemStacks.Length]);
                }
                else
                {
                    slots[i].AddItem(new ItemStackData{ itemData = null, quantity = 0 });
                }
            }
            
        }
    }
}