using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private InventoryScriptableObject startingInventory;
    private InventoryScriptableObject inventory;

    private void Awake()
    {
       inventory = Instantiate(startingInventory);
    }

    private void OnTriggerEnter(Collider other)
    {
        Item currentItem = other.GetComponent<Item>();

        if (currentItem)
        {
            inventory.AddItem(currentItem.item, 1);
            Destroy(currentItem.gameObject);
        }
    }
}
