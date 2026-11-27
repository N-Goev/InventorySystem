using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    [SerializeField] private GameObject inventory;
    private bool isInventoryOpen = false;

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
        inventory.SetActive(true);
    }

    private void CloseInventory() 
    {
        isInventoryOpen = false;
        Time.timeScale = 1.0f;
        inventory.SetActive(false);
    }
}
