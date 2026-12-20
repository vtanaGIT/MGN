using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(Grid))]
public class GridEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        
        // Получаем переменные основного скрипта
        SerializedProperty cols = serializedObject.FindProperty("cols");
        SerializedProperty rows = serializedObject.FindProperty("rows");
        SerializedProperty cells = serializedObject.FindProperty("cells");
        SerializedProperty tile = serializedObject.FindProperty("tile");
        SerializedProperty XSize = serializedObject.FindProperty("XSize");
        SerializedProperty YSize = serializedObject.FindProperty("YSize");
        EditorGUILayout.PropertyField(YSize);
        EditorGUILayout.PropertyField(XSize);
        EditorGUILayout.PropertyField(tile);
        // Отображаем размеры сетки
        EditorGUILayout.PropertyField(cols);
        EditorGUILayout.PropertyField(rows);

        // Ограничиваем размеры
        cols.intValue = Mathf.Max(1, cols.intValue);
        rows.intValue = Mathf.Max(1, rows.intValue);

        // Изменяем размер массива
        int size = rows.intValue * cols.intValue;

        if (cells.arraySize != size)
            cells.arraySize = size;

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Grid", EditorStyles.boldLabel);

        // Рисуем таблицу
        for (int y = 0; y < rows.intValue; y++)
        {
            EditorGUILayout.BeginHorizontal();

            for (int x = 0; x < cols.intValue; x++)
            {
                int index = y * cols.intValue + x;

                SerializedProperty cell =
                    cells.GetArrayElementAtIndex(index);
                cell.boolValue = EditorGUILayout.Toggle(
                    cell.boolValue,
                    GUILayout.Width(15)
                );
            }

            EditorGUILayout.EndHorizontal();
        }

        serializedObject.ApplyModifiedProperties();
    }
}