using UnityEngine;

public class DebugAddItemEvent : IGameEvent
{
    public ItemScriptableObject Item;
    public int Count;

    public DebugAddItemEvent(ItemScriptableObject item, int count)
    {
        Item = item;
        Count = count;
    }
}
