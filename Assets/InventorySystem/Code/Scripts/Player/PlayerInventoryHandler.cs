using System.Collections;
using UnityEngine;

public class PlayerInventoryHandler : MonoBehaviour
{
    [SerializeField] private InventoryScriptableObject startingInventory;
    [SerializeField] private InventoryScriptableObject inventory;

    private void OnEnable()
    {
        EventBus.Add<DebugAddItemEvent>(OnAddItem);
    }

    private void OnDisable()
    {
        EventBus.Remove<DebugAddItemEvent>(OnAddItem);
    }

    private void Awake()
    {
        inventory = Instantiate(startingInventory);
        StartCoroutine(InitializeStartingInventoryCoroutine());
    }

    //Informs the inventory UI about all the starting items in the inventory
    private IEnumerator InitializeStartingInventoryCoroutine()
    {
        yield return new WaitForEndOfFrame();

        if (inventory)
        {
            foreach (InventorySlot currentSlot in inventory.InventorySlots)
            {
                EventBus.Invoke(new ItemAddedToInventoryEvent(currentSlot.Item, currentSlot.Count));
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Item currentItem = other.GetComponentInParent<Item>();
        if (!currentItem) { return; }

        if (inventory.IsFull())
        {
            print("Inventory is full");
            return;
        }

        inventory.AddItem(currentItem.item, 1);
        Destroy(currentItem.gameObject);
    }

    private void OnAddItem(DebugAddItemEvent @event)
    {
        if (inventory.IsFull()) {
            print("Inventory is full");
            return; 
        }

        inventory.AddItem(@event.Item, @event.Count);
    }
}
