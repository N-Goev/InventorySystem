using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class SelectedItemHandler : MonoBehaviour
{
    [SerializeField] private GameObject SelectedItemBorder;
    [SerializeField] private TextMeshProUGUI rarityText;
    [SerializeField] private TextMeshProUGUI statsText;
    [SerializeField] private TextMeshProUGUI itemDescriptionText;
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

        UpdateItemInfo(@event.Item);

        InstantiateSelectedItem(@event.Item);
    }

    private void OnItemDeselected(ItemDeselectedEvent @event)
    {
        disabledImage.SetActive(true);

        ClearItemInfo();

        Destroy(selectedItemObject);
    }

    private void UpdateItemInfo(ItemScriptableObject item)
    {
        rarityText.text = item.Rarity.ToString();
        rarityText.color = GetRarityColor(item.Rarity);

        statsText.text = "";
        foreach (ItemStatSlot currentStat in item.Stats)
        {
            statsText.text += currentStat.ToString() + "\n";
        }
        
        itemDescriptionText.text = item.Description;
    }

    private void ClearItemInfo()
    {
        rarityText.text = "";
        statsText.text = "";
        itemDescriptionText.text = "";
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

    public static UnityEngine.Color GetRarityColor(ItemRarity rarity)
    {
        switch (rarity)
        {
            case ItemRarity.Common:
                return UnityEngine.Color.white;
            case ItemRarity.Uncommon:
                return UnityEngine.Color.green;
            case ItemRarity.Rare:
                return UnityEngine.Color.blue;
            case ItemRarity.Epic:
                return UnityEngine.Color.purple;
            case ItemRarity.Legendary:
                return UnityEngine.Color.orange;
            default:
                return UnityEngine.Color.white;
        }
    }
}
