using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryUIManager : MonoBehaviour
{
    [SerializeField] private GameObject inventoryUI;
    [SerializeField] private InventorySlotUI[] inventorySlots;
    [SerializeField] private float slotAnimationStaggerTime;

    private bool isInventoryOpen = false;

    private void OnEnable()
    {
        EventBus.Add<ItemAddedToInventoryEvent>(OnItemAddedToInventory);
    }

    private void OnDisable()
    {
        EventBus.Remove<ItemAddedToInventoryEvent>(OnItemAddedToInventory);
    }

    private void Awake()
    {
        inventoryUI.SetActive(false);
    }

    public void OnInventoryButtonPressed(InputAction.CallbackContext context)
    {
        if (!context.started) { return; }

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
        Time.timeScale = 0;

        isInventoryOpen = true;
        inventoryUI.SetActive(true);

        StartCoroutine(AnimateInventorySlotsCoroutine());
    }

    private void CloseInventory() 
    {
        StartCoroutine(CloseInventoryCoroutine());
    }

    IEnumerator CloseInventoryCoroutine()
    {
        HideItemSlots();

        yield return new WaitForEndOfFrame();

        EventBus.Invoke(new ItemDeselectedEvent());

        Time.timeScale = 1.0f;

        isInventoryOpen = false;

        inventoryUI.SetActive(false);

        StopAllCoroutines();
    }

    private void HideItemSlots()
    {
        foreach (InventorySlotUI currentSlot in inventorySlots)
        {
            Animator currentAnimator = currentSlot.GetComponent<Animator>();
            currentAnimator.ResetTrigger("Close");
            currentAnimator.SetTrigger("Close");
        }
    }

    private void AddItemToSlot(ItemScriptableObject item, int count)
    {
        foreach (InventorySlotUI currentSlot in inventorySlots)
        {
            if (!currentSlot.IsFull) { 
                currentSlot.AddItem(item, count);
                currentSlot.GetComponent<Animator>().SetTrigger("Open");
                return;
            }
            else if (item.CanStack && currentSlot.currentInventorySlot.Item == item)
            {
                currentSlot.IncreaseCount(count);
                return;
            }
        }
    }

    private void OnItemAddedToInventory(ItemAddedToInventoryEvent @event)
    {
        AddItemToSlot(@event.Item, @event.Count);
    }

    private IEnumerator AnimateInventorySlotsCoroutine()
    {
        foreach(InventorySlotUI currentSlot in inventorySlots)
        {
            if (!currentSlot.IsFull) { continue; }

            Animator currentAnimator = currentSlot.GetComponent<Animator>();
            currentAnimator.ResetTrigger("Open");
            currentAnimator.SetTrigger("Open");

            yield return new WaitForSecondsRealtime(slotAnimationStaggerTime);
        }

        yield return null;
    }
}
