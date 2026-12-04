using System.Collections;
using TMPro;
using UnityEngine;

public class ItemAcquiredPopup : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI itemText;
    [SerializeField] private float delayBeforeHiding;

    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void ShowPopup(ItemScriptableObject item)
    {
        itemText.text = item.name;
        itemText.color = SelectedItemHandler.GetRarityColor(item.Rarity);

        animator.SetTrigger("Show");

        StartCoroutine(HidePopupCoroutine());
    }

    private IEnumerator HidePopupCoroutine()
    {
        yield return new WaitForSecondsRealtime(delayBeforeHiding);

        animator.SetTrigger("Hide");

        yield return new WaitForSecondsRealtime(1);

        Destroy(gameObject);
    }
}
