using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Inventory", menuName = "ScriptableObjects/Inventory")]
public class InventoryScriptableObject : ScriptableObject
{
    [field: SerializeField] public List<InventorySlot> InventorySlots { get; private set; } = new();
    private int maxInventorySize = 20;

    public void AddItem(ItemScriptableObject item, int count)
    {
        if(InventorySlots.Count >= maxInventorySize) { return; }

        bool hasItem = false;

        for (int i = 0; i < InventorySlots.Count; i++)
        {
            InventorySlot currentItemSlot = InventorySlots[i];

            if (currentItemSlot.Item == item)
            {
                currentItemSlot.IncreaseCount(count);
                hasItem = true;
                break;
            }
        }

        if (!hasItem) {
            InventorySlots.Add(new InventorySlot(item, count));
        } 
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
    public int Count;

    public InventorySlot(ItemScriptableObject item, int count)
    {
        Item = item; 
        Count = count;
    }

    public void IncreaseCount(int value) {
        Count += value;
    }
}
