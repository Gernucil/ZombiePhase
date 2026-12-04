using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [Tooltip("”казывать дл€ FallBack логики, если список не проинициализируетс€ при запуске " +
             "с заданным количеством слотов (Ќе важно в билде или редакторе)")] public int _slotsCount;
    private List<Slot> _slots;
    
    public event Action<Slot> ItemAdded;
    private void Awake()
    {
        _slots??= new List<Slot>
        {
            Capacity = _slotsCount
        };
        for (int i = 0; i < _slots.Capacity; i++)
        {
            _slots.Add(new Slot());
        }
    }

    public void AddItem(ItemObject Item)
    {
        if (Item == null) throw new ArgumentNullException($"Sending {Item} is null, fix that");
        
        foreach (Slot slot in _slots)
        {
            if (slot._item == null)
            {
                slot.AddItem(Item);
                ItemAdded?.Invoke(slot);
            }
        }
    }

    public void RemoveItem(ItemObject ItemToRemove)
    {
        if (ItemToRemove == null) return;
        
        foreach (Slot slot in _slots)
        {
            if (slot._item == ItemToRemove)
                slot.ClearSlot();
        } 
    }
    
    public int InventoryCapacity()
    {
        return _slots.Capacity;
    } 
}
