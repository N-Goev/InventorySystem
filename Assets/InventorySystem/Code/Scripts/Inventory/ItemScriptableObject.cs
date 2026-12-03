using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "ScriptableObjects/Item")]
public class ItemScriptableObject : ScriptableObject
{
    public string Name;
    [TextArea(5,10)]
    public string Description;
    public bool CanStack = true;
    public Sprite Icon;
    public GameObject PreviewModel;
}
