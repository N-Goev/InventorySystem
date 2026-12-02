using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    private InventorySlot currentItem;
    [HideInInspector] public bool isFull { get; private set; } = false;

    //ItemSlot
    [SerializeField] private TextMeshProUGUI itemCountText;
    [SerializeField] private Image itemImage;

    public void AddItem(ItemScriptableObject item, int count)
    {
        currentItem = new InventorySlot(item, count);

        isFull = true;

        itemCountText.text = count.ToString();
        itemCountText.gameObject.SetActive(true);

        itemImage.sprite = currentItem.Item.Icon;
    }
}
