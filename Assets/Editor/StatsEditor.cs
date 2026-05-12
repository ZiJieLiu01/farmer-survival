using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Stats), true)]
public class StatsEditor : Editor
{
    public override void OnInspectorGUI()
    {
        if (serializedObject == null || serializedObject.targetObject == null)
        {
            EditorGUILayout.LabelField("Target is null or destroyed.");
            return;
        }

        if (!(serializedObject.targetObject is UnityEngine.Object target) || target == null)
        {
            EditorGUILayout.LabelField("Target object has been destroyed.");
            return;
        }

        serializedObject.Update();

        // Draw m_startingStats normally
        SerializedProperty startingStats = serializedObject.FindProperty("m_startingStats");
        EditorGUILayout.PropertyField(startingStats);

        // Draw m_runtimeStats with enum labels
        SerializedProperty runtimeStats = serializedObject.FindProperty("m_runtimeStats");

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Runtime Stats", EditorStyles.boldLabel);

        for (int i = 0; i < runtimeStats.arraySize; i++)
        {
            SerializedProperty statProp = runtimeStats.GetArrayElementAtIndex(i);
            StatType statType = (StatType)i;
            string label = statType.ToString();

            if (statType == StatType.CurrentHealth)
            {
                SerializedProperty baseValue = statProp.FindPropertyRelative("baseValue");
                EditorGUILayout.PropertyField(baseValue, new GUIContent($"{label}"));
            }
            else
            {
                EditorGUILayout.PropertyField(statProp, new GUIContent(label), true);
            }
        }

        serializedObject.ApplyModifiedProperties();
    }
}