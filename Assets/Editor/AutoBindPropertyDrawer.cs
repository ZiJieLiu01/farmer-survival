using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(AutoBindAttribute))]
public class AutoBindPropertyDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        // Default property field
        EditorGUI.PropertyField(position, property, label);

        // Only run in Edit Mode and during safe EventType
        if (Application.isPlaying || Event.current.type != EventType.Layout)
            return;

        // Check the property and target object are valid
        if (property == null || property.serializedObject == null || property.serializedObject.targetObject == null)
            return;

        // Auto-bind if null
        if (property.objectReferenceValue == null)
        {
            TryAutoBind(property);
        }

        // If still null, mark it red
        if (property.objectReferenceValue == null)
        {
            Color defaultGUIColor = GUI.color;
            GUI.color = Color.red;
            EditorGUI.PropertyField(position, property);

            GUI.color = defaultGUIColor;
        }
    }

    private void TryAutoBind(SerializedProperty property)
    {
        // Get the attribute
        AutoBindAttribute attr = attribute as AutoBindAttribute;
        if (attr == null)
            return;

        // Get the MonoBehaviour/Component for the field
        Component targetComponent = property.serializedObject.targetObject as Component;
        if (targetComponent == null)
            return;

        // Find what type it is
        System.Type targetType = attr.ComponentType ?? fieldInfo.FieldType;

        // Search for the component in the GameObject
        Component foundComponent = targetComponent.GetComponentInChildren(targetType, true) ??
                                    targetComponent.GetComponentInParent(targetType);

        // If found, assign it to the serialized property
        if (foundComponent != null)
        {
            property.objectReferenceValue = foundComponent;
            property.serializedObject.ApplyModifiedProperties();
        }

#if UNITY_EDITOR
        EditorUtility.SetDirty(property.serializedObject.targetObject); // Ensures Unity saves the change
#endif
    }
}
