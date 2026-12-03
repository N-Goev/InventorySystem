using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(ItemStatSlot))]
public class ItemStatSlotPropertyDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        // Using BeginProperty / EndProperty on the parent property means that
        // prefab override logic works on the entire property.
        EditorGUI.BeginProperty(position, label, property);

        // Draw label
        position = EditorGUI.PrefixLabel(position, GUIUtility.GetControlID(FocusType.Passive), label);

        // Don't make child fields be indented
        var indent = EditorGUI.indentLevel;
        EditorGUI.indentLevel = 0;

        // Calculate rects
        var itemRect = new Rect(position.x - 10, position.y, 80, position.height);
        var countRect = new Rect(position.x + 80, position.y, 30, position.height);

        // Draw fields - pass GUIContent.none to each so they are drawn without labels
        EditorGUI.PropertyField(itemRect, property.FindPropertyRelative("Stat"), GUIContent.none);
        EditorGUI.PropertyField(countRect, property.FindPropertyRelative("Amount"), GUIContent.none);

        // Set indent back to what it was
        EditorGUI.indentLevel = indent;

        EditorGUI.EndProperty();
    }
}
