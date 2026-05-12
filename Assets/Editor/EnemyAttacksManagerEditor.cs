using UnityEngine;
using UnityEditor;
using UnityEditorInternal;
using System.Collections.Generic;

[CustomEditor(typeof(EnemyAttacksManager))]
public class EnemyAttacksManagerEditor : Editor
{
    private ReorderableList reorderableList;
    private SerializedProperty attacksProp;

    private void OnEnable()
    {
        attacksProp = serializedObject.FindProperty("m_attacks");

        reorderableList = new ReorderableList(serializedObject, attacksProp, true, true, true, true);

        reorderableList.drawHeaderCallback = (Rect rect) =>
        {
            EditorGUI.LabelField(rect, "Enemy Attacks");
        };

        reorderableList.drawElementCallback = (Rect rect, int index, bool isActive, bool isFocused) =>
        {
            var element = attacksProp.GetArrayElementAtIndex(index);
            rect.y += 2;

            EditorGUI.PropertyField(
                new Rect(rect.x, rect.y, rect.width, EditorGUIUtility.singleLineHeight),
                element, GUIContent.none
            );
        };

        reorderableList.onAddDropdownCallback = (Rect buttonRect, ReorderableList list) =>
        {
            var menu = new GenericMenu();

            string[] guids = AssetDatabase.FindAssets("t:EnemyAttack");
            List<EnemyAttack> allAttacks = new List<EnemyAttack>();
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                EnemyAttack attack = AssetDatabase.LoadAssetAtPath<EnemyAttack>(path);
                if (attack != null)
                {
                    allAttacks.Add(attack);
                }
            }

            if (allAttacks.Count == 0)
            {
                menu.AddDisabledItem(new GUIContent("No EnemyAttacks found"));
            }
            else
            {
                foreach (EnemyAttack attack in allAttacks)
                {
                    menu.AddItem(new GUIContent(attack.name), false, () =>
                    {
                        attacksProp.arraySize++;
                        attacksProp.GetArrayElementAtIndex(attacksProp.arraySize - 1).objectReferenceValue = attack;
                        serializedObject.ApplyModifiedProperties();
                    });
                }
            }

            menu.ShowAsContext();
        };
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(serializedObject.FindProperty("m_attacker"));
        reorderableList.DoLayoutList();

        serializedObject.ApplyModifiedProperties();
    }
}