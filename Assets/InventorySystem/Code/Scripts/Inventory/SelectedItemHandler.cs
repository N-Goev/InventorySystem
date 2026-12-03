using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectedItemHandler : MonoBehaviour
{
    [SerializeField] private GameObject SelectedItemBorder;
    [SerializeField] private TextMeshProUGUI itemDescription;
    [SerializeField] private GameObject disabledImage;

    private GameObject selectedItemObject;

    private void OnEnable()
    {
        EventBus.Add<ItemSelectedEvent>(OnItemSelected);
        EventBus.Add<ItemDeselectedEvent>(OnItemDeselected);
    }

    private void OnDisable()
    {
        EventBus.Remove<ItemSelectedEvent>(OnItemSelected);
        EventBus.Remove<ItemDeselectedEvent>(OnItemDeselected);
    }

    private void OnItemSelected(ItemSelectedEvent @event)
    {
        if (!@event.Item) { return; }

        if (selectedItemObject) { Destroy(selectedItemObject); }

        disabledImage.SetActive(false);

        //Update item description
        itemDescription.text = @event.Item.Description;

        InstantiateSelectedItem(@event.Item);
    }

    private void OnItemDeselected(ItemDeselectedEvent @event)
    {
        disabledImage.SetActive(true);

        //itemImage.sprite = null;
        itemDescription.text = "";

        Destroy(selectedItemObject);
    }

    private void InstantiateSelectedItem(ItemScriptableObject item)
    {
        Vector3 spawnPosition = SelectedItemBorder.transform.position;

        selectedItemObject = Instantiate(item.ItemPrefab, spawnPosition, Quaternion.identity);

        //Add offset to object to fit camera
        Vector3 offsetDirection = SelectedItemBorder.transform.position - Camera.main.transform.position;
        Vector3 offset = offsetDirection * selectedItemObject.GetComponent<Item>().distanceFromCamera;
        selectedItemObject.transform.position += offset;

        //Enable object rotating
        selectedItemObject.GetComponent<Rotatable>().enabled = true;

        SetItemOnTopOfUI(selectedItemObject);
    }

    private void SetItemOnTopOfUI(GameObject item)
    {
        GameObject itemModel = item.GetComponentInChildren<MeshRenderer>().gameObject;

        int onTopLayer = LayerMask.NameToLayer("Always On Top");
        itemModel.layer = onTopLayer;
    }
}
