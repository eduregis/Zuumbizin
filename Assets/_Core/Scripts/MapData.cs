using System.Collections.Generic;
using UnityEngine;

namespace ZoombieBoy.Core {
    [CreateAssetMenu(fileName = "NewMap", menuName = "Puzzle/Map Data")]
    public class MapData : ScriptableObject {
        [Header("Palette Configuration")]
        [SerializeField] private List<TileData> palette = new List<TileData>();
        public List<TileData> Palette => palette;

        [Header("Settings")]
        [SerializeField] private TileData defaultFloor; // Reference to the Floor TileData
        public TileData DefaultFloor => defaultFloor;

        [Header("Grid Data")]
        [SerializeField] private List<TileData> grid = new List<TileData>();
        [SerializeField] private int rows = 0;
        [SerializeField] private int columns = 0;

        [Header("Player Spawn")]
        [SerializeField] private Vector2Int spawnCell = Vector2Int.zero;

        public int Rows => rows;
        public int Columns => columns;
        public Vector2Int SpawnCell => spawnCell;

        public TileData GetTile(int row, int col) {
            if (row < 0 || row >= rows || col < 0 || col >= columns)
                return null;
            int index = (row * columns) + col;
            return grid[index];
        }

        public void SetTile(int row, int col, TileData tile) {
            if (row < 0 || row >= rows || col < 0 || col >= columns) return;
            int index = (row * columns) + col;
            grid[index] = tile;
        }

        public void ClearTile(int row, int col) {
            SetTile(row, col, null);
        }

        public void SetSpawn(int row, int col) {
            if (row < 0 || row >= rows || col < 0 || col >= columns) return;
            TileData tile = GetTile(row, col);
            if (tile == null || tile.block) return;
            spawnCell = new Vector2Int(row, col);
        }

        public void AddRow() {
            int newCols = Mathf.Max(columns, 1);
            if (columns == 0) columns = newCols;
            for (int c = 0; c < columns; c++) grid.Add(null);
            rows++;
        }

        public void RemoveRow() {
            if (rows <= 1) return;
            grid.RemoveRange(grid.Count - columns, columns);
            rows--;
            ClampSpawn();
        }

        public void AddColumn() {
            if (rows == 0) { AddRow(); return; }
            for (int r = rows - 1; r >= 0; r--) {
                int insertIndex = (r * columns) + columns;
                grid.Insert(insertIndex, null);
            }
            columns++;
        }

        public void RemoveColumn() {
            if (columns <= 1) return;
            for (int r = rows - 1; r >= 0; r--) {
                int removeIndex = (r * columns) + (columns - 1);
                grid.RemoveAt(removeIndex);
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