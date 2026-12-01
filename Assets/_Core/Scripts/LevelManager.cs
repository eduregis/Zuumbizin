using UnityEngine;

namespace ZoombieBoy.Core {
    public class LevelManager : MonoBehaviour {
        [Header("References")]
        [SerializeField] private MapData mapData;
        [SerializeField] private Transform levelRoot;
        [SerializeField] private GameObject playerPrefab;

        [Header("Grid")]
        [SerializeField] private float cellSize = 1f;
        [SerializeField] private float playerYOffset = 0.05f;

        private TileData[,] runtimeScenario;
        private TileData[,] runtimeObjects;

        private TileData carriedItem = null;
        private GameObject carriedItemVisual = null;

        private void Start() {
            InitializeRuntimeGrid();
            BuildLevel();
        }

        private void InitializeRuntimeGrid() {
            if (mapData == null) return;

            runtimeScenario = new TileData[mapData.Rows, mapData.Columns];
            runtimeObjects = new TileData[mapData.Rows, mapData.Columns];

            for (int r = 0; r < mapData.Rows; r++) {
                for (int c = 0; c < mapData.Columns; c++) {
                    runtimeScenario[r, c] = mapData.GetScenario(r, c);
                    runtimeObjects[r, c] = mapData.GetObject(r, c);
                }
            }
        }

        public void BuildLevel() {
            if (mapData == null) return;

            if (levelRoot != null) {
                for (int i = levelRoot.childCount - 1; i >= 0; i--)
                    Destroy(levelRoot.GetChild(i).gameObject);
            }

            float centerRow = (mapData.Rows - 1) / 2f;
            float centerCol = (mapData.Columns - 1) / 2f;
            levelRoot.position = new Vector3(-centerCol * cellSize, 0f, centerRow * cellSize);

            for (int r = 0; r < mapData.Rows; r++) {
                for (int c = 0; c < mapData.Columns; c++) {
                    BuildTileAt(r, c);
                }
            }

            if (playerPrefab != null) {
                Vector2Int spawn = mapData.SpawnCell;
                if (!IsWalkable(spawn.x, spawn.y)) spawn = Vector2Int.zero;

                Vector3 spawnPos = CellToWorld(spawn.x, spawn.y);
                spawnPos.y += playerYOffset;

                GameObject playerInstance = Instantiate(playerPrefab, spawnPos, Quaternion.identity);
                playerInstance.transform.SetParent(levelRoot);

                GridMovement movement = playerInstance.GetComponent<GridMovement>();
                if (movement != null) movement.Setup(this);
            }
        }

        private void BuildTileAt(int r, int c) {
            Vector3 pos = CellToWorld(r, c);

            // Draw Default Floor if needed
            TileData scenario = runtimeScenario[r, c];
            if (scenario != null && scenario.hasFloorBelow && mapData.DefaultFloor != null && mapData.DefaultFloor.prefab != null) {
                GameObject floor = Instantiate(mapData.DefaultFloor.prefab, pos, mapData.DefaultFloor.prefab.transform.rotation, levelRoot);
                floor.name = $"DefaultFloor_{r}_{c}";
            }

            // Draw Scenario
            if (scenario != null && scenario.prefab != null) {
                GameObject instance = Instantiate(scenario.prefab, pos, scenario.prefab.transform.rotation, levelRoot);
                instance.name = $"Scenario_{r}_{c}_{scenario.name}";
            }

            // Draw Object
            TileData obj = runtimeObjects[r, c];
            if (obj != null && obj.prefab != null) {
                GameObject instance = Instantiate(obj.prefab, pos, obj.prefab.transform.rotation, levelRoot);
                instance.name = $"Object_{r}_{c}_{obj.name}";
            }
        }

        public void HandleInteraction(Transform player, Vector2Int currentPos, Vector2Int targetPos) {
            if (targetPos.x < 0 || targetPos.x >= mapData.Rows || targetPos.y < 0 || targetPos.y >= mapData.Columns) return;

            TileData targetObj = runtimeObjects[targetPos.x, targetPos.y];
            TileData targetScen = runtimeScenario[targetPos.x, targetPos.y];

            if (carriedItem == null) {
                // PICK UP
                if (targetObj != null && targetObj.type == TileType.PortableItem) {
                    carriedItem = targetObj;
                    runtimeObjects[targetPos.x, targetPos.y] = null; // Remove from grid

                    RebuildTileAt(targetPos.x, targetPos.y);
                    UpdateVisualCarry(player);
                }
            } else {
                // PLACE DOWN
                if (targetObj == null && targetScen != null && targetScen.isPlaceableArea) {
                    bool isWater = targetScen.type == TileType.Water;

                    if (!isWater || carriedItem.placeableInWater) {
                        runtimeObjects[targetPos.x, targetPos.y] = carriedItem;
                        RebuildTileAt(targetPos.x, targetPos.y);

                        carriedItem = null;
                        if (carriedItemVisual != null) Destroy(carriedItemVisual);
                    }
                }
            }
        }

        private void UpdateVisualCarry(Transform player) {
            if (carriedItemVisual != null) Destroy(carriedItemVisual);

            if (carriedItem != null && carriedItem.prefab != null) {
                carriedItemVisual = Instantiate(carriedItem.prefab, player);
                carriedItemVisual.transform.localPosition = new Vector3(0, 1.5f, 0);
            }
        }

        private void RebuildTileAt(int r, int c) {
            Transform oldScen = levelRoot.Find($"Scenario_{r}_{c}_{(runtimeScenario[r, c] != null ? runtimeScenario[r, c].name : "")}");
            // Simpler to just destroy all children of this cell based on name prefix
            foreach (Transform child in levelRoot) {
                if (child.name.StartsWith($"Scenario_{r}_{c}") || child.name.StartsWith($"Object_{r}_{c}")) {
                    Destroy(child.gameObject);
                }
            }
            BuildTileAt(r, c);
        }

        public Vector3 CellToWorld(int row, int col) {
            return new Vector3(col * cellSize, 0f, -(row * cellSize));
        }

        public Vector2Int WorldToCell(Vector3 worldPos) {
            int col = Mathf.RoundToInt(worldPos.x / cellSize);
            int row = Mathf.RoundToInt(-worldPos.z / cellSize);
            return new Vector2Int(row, col);
        }

        public bool IsWalkable(int row, int col) {
            if (runtimeScenario == null || row < 0 || row >= mapData.Rows || col < 0 || col >= mapData.Columns) return false;

            TileData scen = runtimeScenario[row, col];
            TileData obj = runtimeObjects[row, col];

            if (scen == null || scen.block) return false;
            if (obj != null && obj.block) return false;

            return true;
        }
    }
}