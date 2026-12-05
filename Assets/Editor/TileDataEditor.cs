using UnityEditor;
using UnityEngine;
using ZoombieBoy.Core;

[CustomEditor(typeof(TileData))]
public class TileDataEditor : Editor {
    public override void OnInspectorGUI() {
        TileData tile = (TileData)target;
        serializedObject.Update();

        if (tile.icon != null) {
            GUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            GUILayout.Label(tile.icon.texture, GUILayout.Width(64), GUILayout.Height(64));
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();
            EditorGUILayout.Space();
        }

        EditorGUILayout.PropertyField(serializedObject.FindProperty("type"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("mapLayer"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("block"));

        EditorGUILayout.Space();
        if (tile.mapLayer == MapLayer.Scenario) {
            EditorGUILayout.LabelField("Scenario Settings", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("isPlaceableArea"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("hasFloorBelow"));
        } else if (tile.mapLayer == MapLayer.Object) {
            EditorGUILayout.LabelField("Object Settings", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("placeableInWater"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("isPushable"));
            
            // Show walkway only if it can be placed in water
            if (tile.placeableInWater) {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("walkway"));
            }
        }

        EditorGUILayout.Space();
        EditorGUILayout.PropertyField(serializedObject.FindProperty("prefab"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("icon"));

        serializedObject.ApplyModifiedProperties();
    }
}