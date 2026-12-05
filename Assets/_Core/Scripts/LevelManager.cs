using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

namespace ZoombieBoy.Core {
    public enum MoveResult {
        Blocked,    // Cannot move
        Walk,       // Can move freely
        PushOnly    // Cannot walk, but the object was pushed (player stays in place)
    }

    public class LevelManager : MonoBehaviour {
        [Header("References")]
        [SerializeField] private MapData mapData;
        [SerializeField] private Transform levelRoot;
        [SerializeField] private GameObject playerPrefab;

        [Header("Grid")]
        [SerializeField] private float cellSize = 1f;
        [SerializeField] private float playerYOffset = 0.05f;

        [Header("Events")]
        public UnityEvent OnGoalReached; // Event fired when player steps on a Goal

        // Runtime Grid Data (Copied from MapData to avoid modifying the SO at runtime)
        private TileData[,] runtimeScenario;
        private TileData[,] runtimeObjects;

        // Carrying State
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

            // Clear old tiles
            if (levelRoot != null) {
                for (int i = levelRoot.childCount - 1; i >= 0; i--)
                    Destroy(levelRoot.GetChild(i).gameObject);
            }

            // Center the map
            float centerRow = (mapData.Rows - 1) / 2f;
            float centerCol = (mapData.Columns - 1) / 2f;
            if (levelRoot != null) {
                levelRoot.position = new Vector3(-centerCol * cellSize, 0f, centerRow * cellSize);
            }

            // Build all tiles (Scenario + Objects)
            for (int r = 0; r < mapData.Rows; r++) {
                for (int c = 0; c < mapData.Columns; c++) {
                    BuildTileAt(r, c);
                }
            }

            // Spawn Player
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

            // 1. Draw Default Floor if needed
            TileData scenario = runtimeScenario[r, c];
            if (scenario != null && scenario.hasFloorBelow && mapData.DefaultFloor != null && mapData.DefaultFloor.prefab != null) {
                GameObject floor = Instantiate(mapData.DefaultFloor.prefab, pos, mapData.DefaultFloor.prefab.transform.rotation, levelRoot);
                floor.name = $"DefaultFloor_{r}_{c}";
                // Push floor slightly back so it's always behind objects
                floor.transform.position += new Vector3(0, 0, 0.1f);
            }

            // 2. Draw Scenario
            if (scenario != null && scenario.prefab != null) {
                GameObject instance = Instantiate(scenario.prefab, pos, scenario.prefab.transform.rotation, levelRoot);
                instance.name = $"Scenario_{r}_{c}_{scenario.name}";

                // Floor / Water / Goal should be slightly further back
                if (scenario.type == TileType.Floor || scenario.type == TileType.Water || scenario.type == TileType.Goal) {
                    instance.transform.position += new Vector3(0, 0, 0.1f);
                }
            }

            // 3. Draw Object
            TileData obj = runtimeObjects[r, c];
            if (obj != null && obj.prefab != null) {
                GameObject instance = Instantiate(obj.prefab, pos, obj.prefab.transform.rotation, levelRoot);
                instance.name = $"Object_{r}_{c}_{obj.name}";
            }
        }

        // Called by GridMovement when a step is completed
        public void OnPlayerMoved(Vector2Int playerPos) {
            TileData scen = runtimeScenario[playerPos.x, playerPos.y];

            // If the scenario tile is a Goal, trigger the event
            if (scen != null && scen.type == TileType.Goal) {
                OnGoalReached?.Invoke();
            }
        }

        // Called by GridMovement to validate movement and handle pushing
        public MoveResult TryMove(Vector2Int from, Vector2Int to) {
            if (to.x < 0 || to.x >= mapData.Rows || to.y < 0 || to.y >= mapData.Columns) return MoveResult.Blocked;

            // 1. FIRST, check if there is a pushable object in the target cell.
            TileData targetObj = runtimeObjects[to.x, to.y];

            if (targetObj != null && targetObj.isPushable) {
                // If it's pushable, calculate where it would go
                Vector2Int pushTo = to + (to - from);

                if (CanPushTo(pushTo)) {
                    StartCoroutine(PushRoutine(to, pushTo));
                    return MoveResult.PushOnly; // Player doesn't move, but block does
                }
                return MoveResult.Blocked; // Block cannot be pushed (wall or another box behind it)
            }

            // 2. If there's no pushable object, then we check if the cell is walkable (scenario checks, water, etc.)
            if (!IsWalkable(to.x, to.y)) return MoveResult.Blocked;

            return MoveResult.Walk;
        }

        private bool CanPushTo(Vector2Int pos) {
            if (pos.x < 0 || pos.x >= mapData.Rows || pos.y < 0 || pos.y >= mapData.Columns) return false;

            TileData scen = runtimeScenario[pos.x, pos.y];
            TileData obj = runtimeObjects[pos.x, pos.y];

            // Cannot push outside the map, into walls, or into empty spaces
            if (scen == null || scen.block) return false;

            // Cannot push into another object
            if (obj != null) return false;

            // Note: The previous "if (scen.type == TileType.Water) return false;" was removed.
            // This allows pushing blocks into water. If the block has the "walkway" property,
            // it will act as a bridge (handled in IsWalkable).

            return true;
        }

        private IEnumerator PushRoutine(Vector2Int from, Vector2Int to) {
            TileData pushable = runtimeObjects[from.x, from.y];

            // Update data immediately so logic doesn't overlap
            runtimeObjects[to.x, to.y] = pushable;
            runtimeObjects[from.x, from.y] = null;

            // Find the visual object to animate
            Transform visualObj = levelRoot.Find($"Object_{from.x}_{from.y}_{pushable.name}");
            if (visualObj == null) yield break;

            // Rename immediately so it's tracked correctly if interrupted
            visualObj.name = $"Object_{to.x}_{to.y}_{pushable.name}";

            Vector3 startPos = visualObj.position;
            Vector3 endPos = CellToWorld(to.x, to.y);

            // Match the player's step duration (0.18s)
            float duration = 0.18f;
            float t = 0f;

            while (t < 1f) {
                t += Time.deltaTime / duration;
                visualObj.position = Vector3.Lerp(startPos, endPos, Mathf.Clamp01(t));
                yield return null;
            }

            visualObj.position = endPos;
        }

        // Called by GridMovement when the player presses Space/Enter
        public void HandleInteraction(Transform player, Vector2Int currentPos, Vector2Int targetPos) {
            if (targetPos.x < 0 || targetPos.x >= mapData.Rows || targetPos.y < 0 || targetPos.y >= mapData.Columns) return;

            TileData targetObj = runtimeObjects[targetPos.x, targetPos.y];
            TileData targetScen = runtimeScenario[targetPos.x, targetPos.y];

            if (carriedItem == null) {
                // --- PICK UP LOGIC ---
                if (targetObj != null && targetObj.type == TileType.PortableItem && !targetObj.isPushable) {
                    carriedItem = targetObj;
                    runtimeObjects[targetPos.x, targetPos.y] = null;

                    RebuildTileAt(targetPos.x, targetPos.y);
                    UpdateVisualCarry(player);
                }
            } else {
                // --- PLACE DOWN LOGIC ---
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

                Vector3 parentScale = player.lossyScale;
                carriedItemVisual.transform.localScale = new Vector3(
                    1f / parentScale.x,
                    1f / parentScale.y,
                    1f / parentScale.z
                );
                float targetHeight = 1.5f;
                carriedItemVisual.transform.localPosition = new Vector3(
                    0,
                    targetHeight / parentScale.y,
                    -0.1f / parentScale.z
                );

                var sortingGroup = carriedItemVisual.GetComponent<SortingGroup>();
                if (sortingGroup == null) sortingGroup = carriedItemVisual.AddComponent<SortingGroup>();

                sortingGroup.sortingOrder = 2;
            }
        }

        private void RebuildTileAt(int r, int c) {
            // Destroy any visual object currently at this cell
            foreach (Transform child in levelRoot) {
                if (child.name.StartsWith($"DefaultFloor_{r}_{c}") ||
                    child.name.StartsWith($"Scenario_{r}_{c}") ||
                    child.name.StartsWith($"Object_{r}_{c}")) {
                    Destroy(child.gameObject);
                }
            }
            // Rebuild the visuals from the updated runtime grid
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

            // Walkway logic: If object is a walkway over water, it becomes walkable
            if (obj != null && obj.walkway && scen != null && scen.type == TileType.Water) {
                return true;
            }

            // Check scenario (cannot walk into walls or empty space)
            if (scen == null || scen.block) return false;

            // Check object (cannot walk through blocking objects)
            if (obj != null && obj.block) return false;

            return true;
        }

        public void LoadNextStage(MapData nextStageData) {
            if (nextStageData == null) {
                Debug.LogWarning("LevelManager: No next stage provided!");
                return;
            }

            mapData = nextStageData;
            InitializeRuntimeGrid();
            BuildLevel();
        }

        public void LoadNextLevel() {
            if (mapData.NextStage != null) {
                LoadNextStage(mapData.NextStage);
            } else {
                Debug.Log("Fim do jogo! Não há próxima fase.");
            }
        }
    }
}