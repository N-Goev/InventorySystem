using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "ScriptableObjects/Item")]
public class ItemScriptableObject : ScriptableObject
{
    public string Name;
    public ItemRarity Rarity;
    public ItemStatSlot[] Stats;
    [TextArea(5,10)]
    public string Description;
    public bool CanStack = true;
    public Sprite Icon;
    public GameObject ItemPrefab;
}

public enum ItemRarity
{
    Common,
    Uncommon,
    Rare,
    Epic,
    Legendary
}

public enum ItemStat
{
    Damage,
    Heal,
    Block,
    Poison,
    Stun
}

[System.Serializable]
public class ItemStatSlot
{
    public ItemStat Stat;
    public float Amount;

    public ItemStatSlot(ItemStat stat, float amount)
    {
        Stat = stat;
        Amount = amount;
    }

    public override string ToString()
    {
        switch (Stat)
        {
            case ItemStat.Stun:
                return Stat.ToString() + ": " + Amount + " sec";
            default:
                return Stat.ToString() + ": " + Amount;
        }
    }
}