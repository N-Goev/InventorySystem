using UnityEngine;

public class AddItemEvent : IGameEvent
{
    public ItemScriptableObject Item;
    public int Count;

    public AddItemEvent(ItemScriptableObject item, int count)
    {
        Item = item;
        Count = count;
    }
}
