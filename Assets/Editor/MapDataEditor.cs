using UnityEditor;
using UnityEngine;
using ZoombieBoy.Core;

[CustomEditor(typeof(MapData))]
public class MapDataEditor : Editor {
    private TileData selectedScenario;
    private TileData selectedObject;
    private bool isEraserMode = false;
    private bool editingScenario = true;

    public override void OnInspectorGUI() {
        MapData map = (MapData)target;
        serializedObject.Update();

        EditorGUILayout.LabelField("Map Editor", EditorStyles.boldLabel);

        // Settings & Palettes
        EditorGUILayout.PropertyField(serializedObject.FindProperty("defaultFloor"), new GUIContent("Default Floor"), true);
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Level Progression", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(serializedObject.FindProperty("nextStage"), new GUIContent("Next Stage"), true);
        EditorGUILayout.Space();
        EditorGUILayout.PropertyField(serializedObject.FindProperty("scenarioPalette"), new GUIContent("Scenario Palette"), true);
        EditorGUILayout.PropertyField(serializedObject.FindProperty("objectPalette"), new GUIContent("Object Palette"), true);
        serializedObject.ApplyModifiedProperties();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Tools", EditorStyles.boldLabel);

        // Tool Selection
        EditorGUILayout.BeginHorizontal();
        GUI.backgroundColor = isEraserMode ? Color.red : Color.white;
        if (GUILayout.Button("Eraser", GUILayout.Width(60))) {
            isEraserMode = true;
            selectedScenario = null;
            selectedObject = null;
        }
        GUI.backgroundColor = Color.white;

        GUI.backgroundColor = editingScenario ? Color.cyan : Color.white;
        if (GUILayout.Button("Paint Scenario", GUILayout.Width(100))) editingScenario = true;

        GUI.backgroundColor = !editingScenario ? Color.cyan : Color.white;
        if (GUILayout.Button("Paint Objects", GUILayout.Width(100))) editingScenario = false;
        GUI.backgroundColor = Color.white;
        EditorGUILayout.EndHorizontal();

        // Draw Palettes
        EditorGUILayout.BeginHorizontal();
        if (editingScenario) {
            foreach (var t in map.ScenarioPalette) {
                if (t == null) continue;
                GUI.backgroundColor = (t == selectedScenario) ? Color.green : Color.white;
                GUIContent content = new GUIContent(t.icon ? t.icon.texture : null, t.name);
                if (GUILayout.Button(content, GUILayout.Width(40), GUILayout.Height(40))) {
                    selectedScenario = t; isEraserMode = false;
                }
            }
        } else {
            foreach (var t in map.ObjectPalette) {
                if (t == null) continue;
                GUI.backgroundColor = (t == selectedObject) ? Color.green : Color.white;
                GUIContent content = new GUIContent(t.icon ? t.icon.texture : null, t.name);
                if (GUILayout.Button(content, GUILayout.Width(40), GUILayout.Height(40))) {
                    selectedObject = t; isEraserMode = false;
                }
            }
        }
        GUI.backgroundColor = Color.white;
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space();

        // Dimensions
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Add Row")) { Undo.RecordObject(map, "Add Row"); map.AddRow(); Save(map); }
        GUI.enabled = map.Rows > 1;
        if (GUILayout.Button("Remove Row")) { Undo.RecordObject(map, "Remove Row"); map.RemoveRow(); Save(map); }
        GUI.enabled = true;
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Add Column")) { Undo.RecordObject(map, "Add Column"); map.AddColumn(); Save(map); }
        GUI.enabled = map.Columns > 1;
        if (GUILayout.Button("Remove Column")) { Undo.RecordObject(map, "Remove Column"); map.RemoveColumn(); Save(map); }
        GUI.enabled = true;
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space();

        // Grid Rendering
        if (map.Rows == 0 || map.Columns == 0) return;

        for (int r = 0; r < map.Rows; r++) {
            EditorGUILayout.BeginHorizontal();
            for (int c = 0; c < map.Columns; c++) {
                DrawCell(map, r, c);
            }
            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField($"Spawn: (row {map.SpawnCell.x}, col {map.SpawnCell.y})", EditorStyles.miniLabel);
    }

    private void DrawCell(MapData map, int r, int c) {
        TileData scenario = map.GetScenario(r, c);
        TileData obj = map.GetObject(r, c);

        TileData displayTile = editingScenario ? scenario : obj;

        // --- Spawn Button Logic ---
        bool isSpawn = map.SpawnCell.x == r && map.SpawnCell.y == c;

        // A cell is valid for spawn if it has a scenario, the scenario doesn't block, and there is no object
        bool isValidForSpawn = scenario != null && !scenario.block && obj == null;

        GUIStyle spawnStyle = new GUIStyle(GUI.skin.button);
        spawnStyle.fixedWidth = 20;
        spawnStyle.normal.textColor = isSpawn ? Color.green : Color.gray;

        GUI.enabled = isValidForSpawn; // Disables the button if invalid
        if (GUILayout.Button("S", spawnStyle)) {
            Undo.RecordObject(map, "Set Spawn");
            map.SetSpawn(r, c);
            Save(map);
        }
        GUI.enabled = true; // Reset GUI state

        // --- Tile Button Logic ---
        GUIStyle style = new GUIStyle(GUI.skin.button);
        style.fixedWidth = 40; style.fixedHeight = 40;

        bool isInvalidForObject = editingScenario ? false : (scenario == null || !scenario.isPlaceableArea);

        GUI.backgroundColor = isInvalidForObject ? new Color(1f, 0.4f, 0.4f) : Color.white;
        GUI.contentColor = isInvalidForObject && displayTile != null ? new Color(1, 1, 1, 0.3f) : Color.white;

        GUIContent content = new GUIContent(displayTile?.icon?.texture);

        GUI.enabled = !isInvalidForObject || isEraserMode;

        if (GUILayout.Button(content, style)) {
            Undo.RecordObject(map, "Paint");
            if (editingScenario) {
                map.SetScenario(r, c, isEraserMode ? null : selectedScenario);
                if (isEraserMode) map.SetObject(r, c, null);
            } else {
                map.SetObject(r, c, isEraserMode ? null : selectedObject);
            }
            Save(map);
        }

        GUI.enabled = true;
        GUI.backgroundColor = Color.white;
        GUI.contentColor = Color.white;
    }

    private void Save(MapData map) {
        EditorUtility.SetDirty(map);
        AssetDatabase.SaveAssets();
    }
}