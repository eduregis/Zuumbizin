using UnityEngine;
using UnityEngine.SceneManagement;

namespace ZoombieBoy.Core {
    public class GoalHandler : MonoBehaviour {
        [SerializeField] private GameObject playerObject; // Optional: to disable movement on win
        [SerializeField] private bool loadNextScene = false;
        [SerializeField] private string nextSceneName;

        private bool hasTriggered = false;

        // This method will be called by the LevelManager's UnityEvent
        public void OnGoalReached() {
            // Prevent the event from firing multiple times if the player walks back and forth
            if (hasTriggered) return;
            hasTriggered = true;

            Debug.Log("SUCCESS! Level Completed.");

            // 1. Optional: Disable player movement so they can't keep walking around
            if (playerObject != null) {
                var movement = playerObject.GetComponent<GridMovement>();
                if (movement != null) movement.enabled = false;
            }

            // 2. Optional: Load the next scene after a short delay
            if (loadNextScene && !string.IsNullOrEmpty(nextSceneName)) {
                Invoke(nameof(LoadNextLevel), 1.5f); // Wait 1.5 seconds before loading
            }
        }

        private void LoadNextLevel() {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}