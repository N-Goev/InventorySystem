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
        EventBus.Add<ItemDeselectedEvent>(OnItemDeselected);
    }

    private void OnDisable()
    {
        EventBus.Remove<ItemSelectedEvent>(OnOtherItemSelected);
        EventBus.Remove<ItemDeselectedEvent>(OnItemDeselected);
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
        if (currentInventorySlot == null || currentInventorySlot.Item == null) {
            EventBus.Invoke(new ItemDeselectedEvent());
            return;
        }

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

    private void OnItemDeselected(ItemDeselectedEvent @event)
    {
        SelectedPanel.SetActive(false);
    }
}
