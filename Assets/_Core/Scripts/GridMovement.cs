using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ZoombieBoy.Core {
    public class GridMovement : MonoBehaviour {
        private LevelManager levelManager;
        [SerializeField] private float stepDuration = 0.18f;

        // NEW: Reference to the animator script
        [SerializeField] private PlayerAnimator playerAnimator;

        private bool isMoving;
        private Vector2Int pendingDirection = Vector2Int.zero;
        private Vector2Int facingDirection = new Vector2Int(1, 0);

        public float StepDuration => stepDuration;

        public void Setup(LevelManager manager) {
            levelManager = manager;
        }

        private void Update() {
            if (isMoving || levelManager == null) return;

            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            Vector2Int dir = Vector2Int.zero;

            // Read Movement Input
            if (keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame)
                dir = new Vector2Int(-1, 0);
            else if (keyboard.sKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame)
                dir = new Vector2Int(1, 0);
            else if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame)
                dir = new Vector2Int(0, -1);
            else if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame)
                dir = new Vector2Int(0, 1);

            if (dir != Vector2Int.zero) {
                pendingDirection = dir;
                facingDirection = dir;
                TryStep();
            }

            // Read Interact Input
            if (keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame) {
                OnInteract();
            }
        }

        private void OnInteract() {
            Vector2Int currentPos = levelManager.WorldToCell(transform.position);
            Vector2Int targetPos = currentPos + facingDirection;
            levelManager.HandleInteraction(transform, currentPos, targetPos);
        }

        private void TryStep() {
            if (isMoving || pendingDirection == Vector2Int.zero) return;

            Vector2Int current = levelManager.WorldToCell(transform.position);
            Vector2Int target = current + pendingDirection;

            MoveResult result = levelManager.TryMove(current, target);

            if (result == MoveResult.Walk) {
                StartCoroutine(StepRoutine(current, target));
            } else if (result == MoveResult.PushOnly) {
                // Player stays in place, but we lock input while the box moves
                StartCoroutine(WaitForPushRoutine());
            }
        }

        private IEnumerator StepRoutine(Vector2Int from, Vector2Int to) {
            isMoving = true;

            // Pass the direction of the step
            if (playerAnimator != null) {
                Vector2Int moveDir = to - from;
                playerAnimator.PlayWalk(moveDir);
            }

            Vector3 startPos = transform.position;
            Vector3 endPos = levelManager.CellToWorld(to.x, to.y);
            endPos.y = startPos.y;

            float t = 0f;
            while (t < 1f) {
                t += Time.deltaTime / stepDuration;
                transform.position = Vector3.Lerp(startPos, endPos, Mathf.Clamp01(t));
                yield return null;
            }

            transform.position = endPos;
            isMoving = false;

            // Pass the facing direction when stopping
            if (playerAnimator != null) {
                playerAnimator.PlayIdle(facingDirection);
            }

            levelManager.OnPlayerMoved(to);
        }

        private IEnumerator WaitForPushRoutine() {
            isMoving = true;

            if (playerAnimator != null) {
                // Play walk animation facing the pushed block
                playerAnimator.PlayWalk(facingDirection);
            }

            yield return new WaitForSeconds(stepDuration);
            isMoving = false;

            if (playerAnimator != null) {
                playerAnimator.PlayIdle(facingDirection);
            }
        }
    }
}