using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

[CreateAssetMenu(fileName = "New Inventory", menuName = "ScriptableObjects/Inventory")]
public class InventoryScriptableObject : ScriptableObject
{
    [field: SerializeField] public List<InventorySlot> InventorySlots { get; private set; } = new();
    private int maxInventorySize = 20;

    public void AddItem(ItemScriptableObject item, int count)
    {
        if (item.CanStack)
        {
            bool hasItem = false;

            for (int i = 0; i < InventorySlots.Count; i++)
            {
                InventorySlot currentItemSlot = InventorySlots[i];

                if (currentItemSlot.Item == item)
                {
                    currentItemSlot.IncreaseCount(count);
                    EventBus.Invoke(new ItemAddedToInventoryEvent(item, 1));
                    hasItem = true;
                    break;
                }
            }

            if (!hasItem)
            {
                InventorySlots.Add(new InventorySlot(item, count));
                EventBus.Invoke(new ItemAddedToInventoryEvent(item, count));
            }
        }
        else if (!IsFull())
        {
            for(int i = 0; i < count; i++)
            {
                InventorySlots.Add(new InventorySlot(item, 1));
                EventBus.Invoke(new ItemAddedToInventoryEvent(item, 1));
            }
        }
    }

    public bool IsFull()
    {
        return InventorySlots.Count >= maxInventorySize;
    }

    public void ClearInventory()
    {
        InventorySlots.Clear();
    }
}

[System.Serializable]
public class InventorySlot
{
    public ItemScriptableObject Item;
    public int Count = 1;

    public InventorySlot(ItemScriptableObject item, int count)
    {
        Item = item; 
        Count = count;
    }

    public void IncreaseCount(int value) {
        Count += value;
    }
}
