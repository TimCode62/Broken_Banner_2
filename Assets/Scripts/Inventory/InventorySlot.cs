using UnityEngine;

public class InventorySlot : Slot
{
    public override bool CanAcceptItem(ItemData newItem)
    {
        return true; 
    }
}