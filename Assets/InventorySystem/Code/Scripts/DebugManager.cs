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
            EventBus.Invoke(new DebugAddItemEvent(randItem, 1));
        }
    }

    public void QuitGame(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            Application.Quit();
        }
    }
}
