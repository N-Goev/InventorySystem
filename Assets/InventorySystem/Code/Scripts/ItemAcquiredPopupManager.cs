using System;
using UnityEngine;

public class ItemAcquiredPopupManager : MonoBehaviour
{
    [SerializeField] private GameObject itemAcquiredPopupPrefab;

    private void OnEnable()
    {
        EventBus.Add<ItemAddedToInventoryEvent>(OnItemAcquired);
    }

    private void OnDisable()
    {
        EventBus.Remove<ItemAddedToInventoryEvent>(OnItemAcquired);
    }

    private void OnItemAcquired(ItemAddedToInventoryEvent @event)
    {
        if(Time.realtimeSinceStartup < 0.5f) { return; }

        GameObject newPopup = Instantiate(itemAcquiredPopupPrefab, gameObject.transform);

        newPopup.GetComponent<ItemAcquiredPopup>().ShowPopup(@event.Item);
    }
}
