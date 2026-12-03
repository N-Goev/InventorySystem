using UnityEngine;

public class ItemSelectedEvent : IGameEvent
{
    public ItemScriptableObject Item;
    public GameObject ItemSlotUI;

    public ItemSelectedEvent(ItemScriptableObject item, GameObject itemSlotUI)
    {
        Item = item;
        ItemSlotUI = itemSlotUI;
    }
}
