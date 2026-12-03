using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] private GameObject SelectedPanel;
    [SerializeField] private Image itemImage;
    [SerializeField] private TextMeshProUGUI itemCountText;

    [HideInInspector] public InventorySlot currentInventorySlot;
    [HideInInspector] public bool IsFull { get; private set; } = false;

    private void OnEnable()
    {
        EventBus.Add<ItemSelectedEvent>(OnOtherItemSelected);
    }

    private void OnDisable()
    {
        EventBus.Remove<ItemSelectedEvent>(OnOtherItemSelected);
    }

    public void AddItem(ItemScriptableObject item, int count)
    {
        currentInventorySlot = new InventorySlot(item, count);

        IsFull = true;

        itemImage.sprite = currentInventorySlot.Item.Icon;

        if (item.CanStack)
        {
            itemCountText.text = count.ToString();
            itemCountText.gameObject.SetActive(true);
        }
    }

    public void IncreaseCount(int count)
    {
        currentInventorySlot.IncreaseCount(count);

        itemCountText.text = currentInventorySlot.Count.ToString();
    }

    public void SelectSlot()
    {
        if (currentInventorySlot == null || currentInventorySlot.Item == null) { return; }

        SelectedPanel.SetActive(true);

        EventBus.Invoke(new ItemSelectedEvent(currentInventorySlot.Item, gameObject));
    }

    private void OnOtherItemSelected(ItemSelectedEvent @event)
    {
        if (!@event.Item) { return; }

        if (@event.ItemSlotUI != gameObject)
        {
            SelectedPanel.SetActive(false);
        }
    }
}
