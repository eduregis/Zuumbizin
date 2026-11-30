using UnityEditor;
using UnityEngine;
using ZoombieBoy.Core;

[CustomEditor(typeof(MapData))]
public class MapDataEditor : Editor {
    private TileData selectedTile;
    private bool isEraserMode = false;

    public override void OnInspectorGUI() {
        MapData map = (MapData)target;

        serializedObject.Update();

        EditorGUILayout.LabelField("Map Editor", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        // 1. Draw Settings
        EditorGUILayout.PropertyField(serializedObject.FindProperty("defaultFloor"), new GUIContent("Default Floor"), true);
        EditorGUILayout.Space();

        // 2. Draw Palette Array
        EditorGUILayout.PropertyField(serializedObject.FindProperty("palette"), new GUIContent("Palette"), true);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Tools", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();

        // Eraser button
        GUI.backgroundColor = isEraserMode ? Color.red : Color.white;
        if (GUILayout.Button("Eraser", GUILayout.Height(40), GUILayout.Width(60))) {
            isEraserMode = true;
            selectedTile = null;
        }
        GUI.backgroundColor = Color.white;

        // Draw Palette Buttons
        if (map.Palette != null) {
            foreach (var tileData in map.Palette) {
                if (tileData == null) continue;

                GUIStyle style = new GUIStyle(GUI.skin.button);
                style.fixedWidth = 40;
                style.fixedHeight = 40;

                // Highlight selected with background color
                GUI.backgroundColor = (tileData == selectedTile) ? Color.green : Color.white;

                GUIContent content = new GUIContent(tileData.icon != null ? tileData.icon.texture : null, tileData.name);
                if (GUILayout.Button(content, style)) {
                    selectedTile = tileData;
                    isEraserMode = false;
                }
            }
        }
        GUI.backgroundColor = Color.white; // Reset color
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.Space();

        // 3. Dimension controls
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Add Row")) {
            Undo.RecordObject(map, "Add Row");
            map.AddRow();
            Save(map);
        }
        GUI.enabled = map.Rows > 1;
        if (GUILayout.Button("Remove Row")) {
            Undo.RecordObject(map, "Remove Row");
            map.RemoveRow();
            Save(map);
        }
        GUI.enabled = true;
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Add Column")) {
            Undo.RecordObject(map, "Add Column");
            map.AddColumn();
            Save(map);
        }
        GUI.enabled = map.Columns > 1;
        if (GUILayout.Button("Remove Column")) {
            Undo.RecordObject(map, "Remove Column");
            map.RemoveColumn();
            Save(map);
        }
        GUI.enabled = true;
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space();

        // 4. Grid rendering
        if (map.Rows == 0 || map.Columns == 0) {
            EditorGUILayout.HelpBox("Add a row to start building the map.", MessageType.Info);
            return;
        }

        for (int r = 0; r < map.Rows; r++) {
            EditorGUILayout.BeginHorizontal();
            for (int c = 0; c < map.Columns; c++) {
                bool isSpawn = map.SpawnCell.x == r && map.SpawnCell.y == c;
                TileData currentTile = map.GetTile(r, c);

                // Spawn button
                GUIStyle spawnStyle = new GUIStyle(GUI.skin.button);
                spawnStyle.fixedWidth = 20;
                spawnStyle.normal.textColor = isSpawn ? Color.green : Color.gray;
                if (GUILayout.Button("S", spawnStyle)) {
                    Undo.RecordObject(map, "Set Spawn");
                    map.SetSpawn(r, c);
                    Save(map);
                }

                // Tile Cell button
                GUIStyle cellStyle = new GUIStyle(GUI.skin.button);
                cellStyle.fixedWidth = 30;
                cellStyle.fixedHeight = 30;

                GUIContent cellContent = new GUIContent("");
                if (currentTile != null && currentTile.icon != null) {
                    cellContent.image = currentTile.icon.texture;
                }

                if (GUILayout.Button(cellContent, cellStyle)) {
                    Undo.RecordObject(map, "Paint Tile");
                    if (isEraserMode) {
                        map.ClearTile(r, c);
                    } else {
                        map.SetTile(r, c, selectedTile);
                    }
                    Save(map);
                }
            }
            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField($"Dimensions: {map.Rows} rows x {map.Columns} cols", EditorStyles.miniLabel);
        EditorGUILayout.LabelField($"Spawn: (row {map.SpawnCell.x}, col {map.SpawnCell.y})", EditorStyles.miniLabel);

        serializedObject.ApplyModifiedProperties();
    }

    private void Save(MapData map) {
        EditorUtility.SetDirty(map);
        AssetDatabase.SaveAssets();
    }
}