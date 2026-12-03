using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectedItemHandler : MonoBehaviour
{
    [SerializeField] private Image itemImage;
    [SerializeField] private TextMeshProUGUI itemDescription;
    [SerializeField] private GameObject disabledImage;

    private void OnEnable()
    {
        EventBus.Add<ItemSelectedEvent>(OnItemSelected);
    }

    private void OnDisable()
    {
        EventBus.Remove<ItemSelectedEvent>(OnItemSelected);
    }

    private void OnItemSelected(ItemSelectedEvent @event)
    {
        if (!@event.Item) { return; }

        itemImage.sprite = @event.Item.Icon;
        itemDescription.text = @event.Item.Description;

        disabledImage.SetActive(false);
    }
}
