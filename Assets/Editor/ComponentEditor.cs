using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Component))]
public class ComponentEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        SerializedProperty maxLevel = serializedObject.FindProperty("maxLevel");
        SerializedProperty thresholds = serializedObject.FindProperty("xpForLevel");

        EditorGUILayout.PropertyField(serializedObject.FindProperty("type"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("elements"), new GUIContent("Элементы (если пусто - берётся Type)"), true);
        EditorGUILayout.DelayedIntField(maxLevel, new GUIContent("Макс. уровень"));
        maxLevel.intValue = Mathf.Max(1, maxLevel.intValue);
        thresholds.arraySize = maxLevel.intValue - 1;

        EditorGUILayout.LabelField("Всего опыта для уровня", EditorStyles.boldLabel);
        for (int i = 0; i < thresholds.arraySize; i++)
        {
            EditorGUILayout.DelayedIntField(thresholds.GetArrayElementAtIndex(i), new GUIContent("Уровень " + (i + 2)));
        }

        EditorGUILayout.Space(10);
        EditorGUILayout.PropertyField(serializedObject.FindProperty("xp"), new GUIContent("Текущий опыт"));
        serializedObject.ApplyModifiedProperties();

        Component monster = (Component)target;
        EditorGUILayout.LabelField("Текущий уровень", monster.Level + " / " + monster.MaxLevel);

        // кнопка для проверки в Play Mode
        if (Application.isPlaying && GUILayout.Button("+50 XP"))
        {
            monster.AddXp(50);
        }
    }
}
