using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ZoombieBoy.Core {
    public class GridMovement : MonoBehaviour {
        private LevelManager levelManager;
        [SerializeField] private float stepDuration = 0.18f;

        private bool isMoving;
        private Vector2Int pendingDirection = Vector2Int.zero;
        private Vector2Int facingDirection = new Vector2Int(1, 0); // Default to Right

        public void Setup(LevelManager manager) {
            levelManager = manager;
        }

        private void Update() {
            if (isMoving || levelManager == null) return;

            var keyboard = Keyboard.current;
            if (keyboard == null) {
                Debug.LogWarning("Keyboard not found!");
                return;
            }

            Vector2Int dir = Vector2Int.zero;

            // Read Movement (Using W/S/A/D and Arrows)
            if (keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame)
                dir = new Vector2Int(-1, 0); // Up
            else if (keyboard.sKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame)
                dir = new Vector2Int(1, 0);  // Down
            else if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame)
                dir = new Vector2Int(0, -1); // Left
            else if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame)
                dir = new Vector2Int(0, 1);  // Right

            // If a direction was pressed, try to step
            if (dir != Vector2Int.zero) {
                pendingDirection = dir;
                facingDirection = dir;
                TryStep();
            }

            // Read Interact
            if (keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame) {
                OnInteract();
            }
        }

        private void OnInteract() {
            Vector2Int currentPos = levelManager.WorldToCell(transform.position);
            Vector2Int targetPos = currentPos + facingDirection;

            Debug.Log($"Interact pressed! Checking cell: {targetPos.x}, {targetPos.y}");
            levelManager.HandleInteraction(transform, currentPos, targetPos);
        }

        private void TryStep() {
            if (isMoving || pendingDirection == Vector2Int.zero) return;

            Vector2Int current = levelManager.WorldToCell(transform.position);
            Vector2Int target = current + pendingDirection;

            if (!levelManager.IsWalkable(target.x, target.y)) {
                Debug.Log($"Blocked! Cannot walk to {target.x}, {target.y}");
                return;
            }

            StartCoroutine(StepRoutine(current, target));
        }

        private IEnumerator StepRoutine(Vector2Int from, Vector2Int to) {
            isMoving = true;

            Vector3 startPos = levelManager.CellToWorld(from.x, from.y);
            Vector3 endPos = levelManager.CellToWorld(to.x, to.y);

            // Keep the Y offset from the player
            startPos.y = transform.position.y;
            endPos.y = transform.position.y;

            float t = 0f;
            while (t < 1f) {
                t += Time.deltaTime / stepDuration;
                transform.position = Vector3.Lerp(startPos, endPos, Mathf.Clamp01(t));
                yield return null;
            }

            transform.position = endPos;
            isMoving = false;
        }
    }
}