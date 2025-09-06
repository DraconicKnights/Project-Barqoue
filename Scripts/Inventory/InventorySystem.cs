using System;
using System.Collections.Generic;
using System.Linq;
using Inventory;
using ScriptObjects.Items;
using UnityEngine;

public class InventorySystem : MonoBehaviour
{
    [SerializeField] private int InventorySize = 20;
    private List<InventorySlot> _inventorySlots;

    public event Action OnInventoryChanged;

    private void Awake()
    {
        _inventorySlots = new List<InventorySlot>(InventorySize);
        for (int i = 0; i < InventorySize; i++)
        {
            _inventorySlots.Add(new InventorySlot());
        }
    }

    public bool AddItem(ItemData item, int quantity = 1)
    {
        if (item == null)
        {
            return false;
        }
        
        if (item.IsStackable)
        {
            var existingSlot = FindSlotWithItem(item);
            if (existingSlot != null)
            {
                existingSlot.AddQuantity(quantity);
                OnInventoryChanged?.Invoke();
                return true;
            }
        }

        var emptySlot = FindEmptySlot();
        if (emptySlot != null)
        {
            emptySlot.SetItem(item, quantity);
            OnInventoryChanged?.Invoke();
            return true;
        }

        Debug.LogWarning("Inventory is full!");
        return false;
    }
    
    public bool RemoveItem(ItemData item, int quantity = 1)
    {
        var slot = FindSlotWithItem(item);
        if (slot == null)
        {
            Debug.LogWarning("Item not found in inventory.");
            return false;
        }

        if (!slot.RemoveQuantity(quantity))
        {
            _inventorySlots.Remove(slot); 
        }

        OnInventoryChanged?.Invoke();
        return true;
    }

    // Item Equipment Logic
    public void EquipItem(ItemData item)
    {
        if (!_inventorySlots.Exists(slot => slot.Item == item))
        {
            Debug.LogWarning("Item not found in inventory.");
            return;
        }

        Debug.Log($"{item.Name} equipped.");
    }

    // Find Empty slot within inventory
    private InventorySlot FindEmptySlot()
    {
        return _inventorySlots.FirstOrDefault(slot => slot.IsEmpty);
    }

    // Find a slot containing a specific provided item data
    private InventorySlot FindSlotWithItem(ItemData item)
    {
        return _inventorySlots.FirstOrDefault(slot => slot.Item == item);
    }

    // Get all items in the inventory
    public List<ItemData> GetAllItems()
    {
        return _inventorySlots.Where(slot => !slot.IsEmpty).Select(slot => slot.Item).ToList();
    }
}
