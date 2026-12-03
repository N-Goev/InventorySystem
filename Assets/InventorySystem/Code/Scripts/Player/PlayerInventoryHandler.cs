using System;
using UnityEngine;
using static UnityEditor.Progress;

public class PlayerInventoryHandler : MonoBehaviour
{
    [SerializeField] private InventoryScriptableObject startingInventory;
    [SerializeField] private InventoryScriptableObject inventory;

    private void OnEnable()
    {
        EventBus.Add<AddItemEvent>(OnAddItem);
    }

    private void OnDisable()
    {
        EventBus.Remove<AddItemEvent>(OnAddItem);
    }

    private void Awake()
    {
        inventory = Instantiate(startingInventory);
        InitializeStartingInventory();
    }

    //Informs the inventory UI about all the starting items in the inventory
    private void InitializeStartingInventory()
    {
        if (inventory)
        {
            foreach(InventorySlot currentSlot in inventory.InventorySlots)
            {
                EventBus.Invoke(new ItemAddedToInventoryEvent(currentSlot.Item, currentSlot.Count));
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Item currentItem = other.GetComponentInParent<Item>();

        if (currentItem)
        {
            inventory.AddItem(currentItem.item, 1);
            Destroy(currentItem.gameObject);

            print("Item picked up: " + currentItem.item.name);
        }
    }

    private void OnAddItem(AddItemEvent @event)
    {
        inventory.AddItem(@event.Item, @event.Count);
    }
}
