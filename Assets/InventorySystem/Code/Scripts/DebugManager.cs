using UnityEngine;
using UnityEngine.InputSystem;

public class DebugManager : MonoBehaviour
{
    [SerializeField] private ItemScriptableObject[] allItems;
    
    public void AddRandomItem(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            int randItemIndex = Random.Range(0, allItems.Length);
            ItemScriptableObject randItem = allItems[randItemIndex];
            EventBus.Invoke(new AddItemEvent(randItem, 1));

            Debug.Log("Tried adding random item to inventory: " + randItem.name);
        }
    }
}
