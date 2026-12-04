using UnityEngine;

namespace ZoombieBoy.Core {
    public class PlayerAnimator : MonoBehaviour {
        [Header("References")]
        [SerializeField] private Animator animator;
        [SerializeField] private SpriteRenderer spriteRenderer; // O SpriteVisual (filho)

        private readonly int isWalkingHash = Animator.StringToHash("IsWalking");

        // Track the last horizontal direction to handle sprite flipping
        private float lastDirX = 1f; // Defaults to facing right

        private void Awake() {
            if (animator == null) animator = GetComponent<Animator>();
            if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        // Called by GridMovement when a step begins
        public void PlayWalk(Vector2Int direction) {
            UpdateState(true, direction);
        }

        // Called by GridMovement when a step ends
        public void PlayIdle(Vector2Int direction) {
            UpdateState(false, direction);
        }

        private void UpdateState(bool walking, Vector2Int direction) {
            if (animator == null) return;

            // Update the animator state
            animator.SetBool(isWalkingHash, walking);

            // Handle Sprite Flip for Left/Right
            // If moving horizontally, update the facing direction.
            // If moving vertically, keep the last horizontal facing direction.
            if (direction.y != 0) { // Moving Right or Left
                lastDirX = direction.y > 0 ? 1f : -1f;
            }

            // Apply the flip based on the last known horizontal direction
            // (Assuming the base sprite is facing Right)
            spriteRenderer.flipX = lastDirX < 0;
        }
    }
}