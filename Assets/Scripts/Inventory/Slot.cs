using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public abstract class Slot : MonoBehaviour, IDropHandler {

    public ItemStackData itemStack;
    public int slotIndex;
    private Image itemImage;
    private Inventory inventory;
    [SerializeField] private InventoryUI inventoryUI;

    private void Awake()
    {
        itemImage = transform.Find("ItemImage").GetComponent<Image>();
        UpdateSlotUI();
    }

    private void Start()
    {
        inventory = FindAnyObjectByType<Inventory>();
    }

    public void OnDrop(PointerEventData eventData)
    {
        var draggable = eventData.pointerDrag.GetComponent<Draggable>();
        if (draggable == null) return;

        Slot sourceSlot = draggable.originalParent.GetComponent<Slot>();
        Slot targetSlot = GetComponent<Slot>();

        if (CanAcceptItem(sourceSlot.itemStack.itemData) && sourceSlot.CanAcceptItem(itemStack.itemData))
        {
            SwapItems(sourceSlot, targetSlot);
            inventoryUI.UpdateInventoryUI(inventory);
        }
        else
        {
            // Optionally, provide feedback that the item cannot be placed here
            Debug.Log("Cannot place item here.");
        }
    }

    private void SwapItems(Slot sourceSlot, Slot targetSlot)
    {
        if (AreBothItemInInventory(sourceSlot, targetSlot))
        {
            SwapInInventory(sourceSlot, targetSlot);
        }
        else
        {
            SwapBetweenInventoryAndEquipment(sourceSlot, targetSlot);
        }

    }

    private void SwapInInventory(Slot slotA, Slot slotB)
    {
        inventory.itemStacks[slotA.slotIndex] = slotB.itemStack;
        inventory.itemStacks[slotB.slotIndex] = slotA.itemStack;
    }
    
    private void SwapBetweenInventoryAndEquipment(Slot slotA, Slot slotB)
    {
        if (slotA.slotIndex < inventory.itemStacks.Length)
        {
            // slotA is in inventory, slotB is in equipment
            ItemStackData temp = inventory.itemStacks[slotA.slotIndex];
            inventory.itemStacks[slotA.slotIndex] = inventory.currentPlayerUnit.unitData.equipments[slotB.slotIndex - inventory.itemStacks.Length];
            inventory.currentPlayerUnit.unitData.equipments[slotB.slotIndex - inventory.itemStacks.Length] = temp;
        }
        else
        {
            // slotA is in equipment, slotB is in inventory
            ItemStackData temp = inventory.currentPlayerUnit.unitData.equipments[slotA.slotIndex - inventory.itemStacks.Length];
            inventory.currentPlayerUnit.unitData.equipments[slotA.slotIndex - inventory.itemStacks.Length] = inventory.itemStacks[slotB.slotIndex];
            inventory.itemStacks[slotB.slotIndex] = temp;
        }
    }

    private bool AreBothItemInInventory(Slot slotA, Slot slotB)
    {
        return slotA.slotIndex < inventory.itemStacks.Length && slotB.slotIndex < inventory.itemStacks.Length;
    }

    public abstract bool CanAcceptItem(ItemData newItem);

    public void UpdateSlotUI()
    {
        // Mettre à jour l'interface utilisateur du slot ici
        

        if (itemStack.itemData != null)
        {
            itemImage.sprite = itemStack.itemData.icon;
            itemImage.enabled = true;
        }
        else
        {
            itemImage.sprite = null;
            itemImage.enabled = false;
        }
    }

    public void AddItem(ItemStackData newItemStack)
    {
        itemStack = newItemStack;
        UpdateSlotUI();
    }
}