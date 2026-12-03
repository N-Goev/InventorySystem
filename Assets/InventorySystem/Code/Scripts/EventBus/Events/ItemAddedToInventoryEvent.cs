
public class ItemAddedToInventoryEvent : IGameEvent
{
    public ItemScriptableObject Item;
    public int Count;

    public ItemAddedToInventoryEvent(ItemScriptableObject item, int count) {
        Item = item;
        Count = count;
    }
}
