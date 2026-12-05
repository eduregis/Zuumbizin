using System.Collections.Generic;
using UnityEngine;

namespace ZoombieBoy.Core {
    [CreateAssetMenu(fileName = "[map] New Map", menuName = "Puzzle/Map Data")]
    public class MapData : ScriptableObject {
        [Header("Palettes")]
        [SerializeField] private List<TileData> scenarioPalette = new List<TileData>();
        [SerializeField] private List<TileData> objectPalette = new List<TileData>();

        public List<TileData> ScenarioPalette => scenarioPalette;
        public List<TileData> ObjectPalette => objectPalette;

        [Header("Settings")]
        [SerializeField] private TileData defaultFloor;
        public TileData DefaultFloor => defaultFloor;

        [Header("Grid Data")]
        [SerializeField] private List<TileData> scenarioGrid = new List<TileData>();
        [SerializeField] private List<TileData> objectGrid = new List<TileData>();

        [SerializeField] private int rows = 0;
        [SerializeField] private int columns = 0;

        [Header("Player Spawn")]
        [SerializeField] private Vector2Int spawnCell = Vector2Int.zero;

        [Header("Level Progression")]
        [Tooltip("The map that will load after completing this one.")]
        [SerializeField] private MapData nextStage;
        public MapData NextStage => nextStage;

        public int Rows => rows;
        public int Columns => columns;
        public Vector2Int SpawnCell => spawnCell;

        public TileData GetScenario(int r, int c) {
            if (r < 0 || r >= rows || c < 0 || c >= columns) return null;
            return scenarioGrid[(r * columns) + c];
        }

        public TileData GetObject(int r, int c) {
            if (r < 0 || r >= rows || c < 0 || c >= columns) return null;
            return objectGrid[(r * columns) + c];
        }

        public void SetScenario(int r, int c, TileData tile) {
            if (r < 0 || r >= rows || c < 0 || c >= columns) return;
            scenarioGrid[(r * columns) + c] = tile;
        }

        public void SetObject(int r, int c, TileData tile) {
            if (r < 0 || r >= rows || c < 0 || c >= columns) return;
            objectGrid[(r * columns) + c] = tile;
        }

        public void SetSpawn(int r, int c) {
            if (r < 0 || r >= rows || c < 0 || c >= columns) return;

            TileData scen = GetScenario(r, c);
            TileData obj = GetObject(r, c);

            // Must have a scenario, cannot be a blocking scenario, and cannot be inside an object
            if (scen == null || scen.block) return;
            if (obj != null) return;

            spawnCell = new Vector2Int(r, c);
        }

        public void AddRow() {
            int newCols = Mathf.Max(columns, 1);
            if (columns == 0) columns = newCols;
            for (int c = 0; c < columns; c++) {
                scenarioGrid.Add(null);
                objectGrid.Add(null);
            }
            rows++;
        }

        public void RemoveRow() {
            if (rows <= 1) return;
            scenarioGrid.RemoveRange(scenarioGrid.Count - columns, columns);
            objectGrid.RemoveRange(objectGrid.Count - columns, columns);
            rows--;
            ClampSpawn();
        }

        public void AddColumn() {
            if (rows == 0) { AddRow(); return; }
            for (int r = rows - 1; r >= 0; r--) {
                int insertIndex = (r * columns) + columns;
                scenarioGrid.Insert(insertIndex, null);
                objectGrid.Insert(insertIndex, null);
            }
            columns++;
        }

        public void RemoveColumn() {
            if (columns <= 1) return;
            for (int r = rows - 1; r >= 0; r--) {
                int removeIndex = (r * columns) + (columns - 1);
                scenarioGrid.RemoveAt(removeIndex);
                objectGrid.RemoveAt(removeIndex);
            }
            columns--;
            ClampSpawn();
        }

        private void ClampSpawn() {
            int r = Mathf.Clamp(spawnCell.x, 0, Mathf.Max(0, rows - 1));
            int c = Mathf.Clamp(spawnCell.y, 0, Mathf.Max(0, columns - 1));
            spawnCell = new Vector2Int(r, c);
        }
    }
}