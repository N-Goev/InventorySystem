using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    [SerializeField] private GameObject inventoryUI;
    [SerializeField] private InventorySlotUI[] inventorySlots;

    private bool isInventoryOpen = false;

    private void Awake()
    {
        inventoryUI.SetActive(false);
    }

    public void OnInventoryButtonPressed()
    {
        if (isInventoryOpen)
        {
            CloseInventory();
        }
        else
        {
            OpenInventory();
        }
    }

    private void OpenInventory()
    {
        isInventoryOpen = true;
        Time.timeScale = 0;
        inventoryUI.SetActive(true);
    }

    private void CloseInventory() 
    {
        isInventoryOpen = false;
        Time.timeScale = 1.0f;
        inventoryUI.SetActive(false);
    }

    private void AddItemToSlot(ItemScriptableObject item, int count)
    {
        foreach (InventorySlotUI currentSlot in inventorySlots)
        {
            if (currentSlot.isFull == false) { 
                currentSlot.AddItem(item, count);
                return;
            }

        }
    }
}
