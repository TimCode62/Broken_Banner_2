using UnityEngine;

public class EquipementSlot : Slot
{
    public ItemType acceptedType;

    public override bool CanAcceptItem(ItemData newItem)
    {
        // Logique pour vérifier si l'item peut être équipé dans ce slot

        if (newItem == null) return true; // Permet de retirer un item
        
        return newItem.type == acceptedType;
    }
}