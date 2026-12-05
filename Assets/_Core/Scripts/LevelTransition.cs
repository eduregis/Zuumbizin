using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ZoombieBoy.Core {
    [RequireComponent(typeof(RectTransform))]
    public class LevelTransition : MonoBehaviour {
        [Header("Settings")]
        [Tooltip("The RectTransform of the shadow image.")]
        [SerializeField] private RectTransform shadowTransform;
        [SerializeField] private float screenWidth = 1920f; // Adjust to your resolution
        [SerializeField] private float slideDuration = 0.5f;

        [Header("Events")]
        [Tooltip("Invoked exactly when the screen is fully black.")]
        public UnityEvent OnScreenCovered;

        [Tooltip("Invoked after the shadow has finished sliding out.")]
        public UnityEvent OnTransitionComplete;

        private Vector2 centerPos;
        private Vector2 startPosLeft;
        private Vector2 endPosRight;

        private void Awake() {
            // Calculate positions based on screen width
            centerPos = Vector2.zero;
            startPosLeft = new Vector2(-screenWidth, 0);
            endPosRight = new Vector2(screenWidth, 0);

            // Start off-screen
            shadowTransform.anchoredPosition = startPosLeft;
            gameObject.SetActive(false); // Hide UI until triggered
        }

        // Call this method from the OnGoalReached event
        public void StartTransition() {
            gameObject.SetActive(true);
            StopAllCoroutines();
            StartCoroutine(TransitionRoutine());
        }

        private IEnumerator TransitionRoutine() {
            // 1. Slide IN (Left to Center)
            float timer = 0f;
            shadowTransform.anchoredPosition = startPosLeft;

            while (timer < slideDuration) {
                timer += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(timer / slideDuration);
                t = 1f - Mathf.Pow(1f - t, 3f); // Ease Out
                shadowTransform.anchoredPosition = Vector2.Lerp(startPosLeft, centerPos, t);
                yield return null;
            }
            shadowTransform.anchoredPosition = centerPos;

            // 2. Screen is covered! Fire event to load the next level
            OnScreenCovered?.Invoke();

            // Wait a tiny bit so the transition feels natural
            yield return new WaitForSecondsRealtime(0.1f);

            // 3. Slide OUT (Center to Right)
            timer = 0f;
            while (timer < slideDuration) {
                timer += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(timer / slideDuration);
                t = t * t; // Ease In
                shadowTransform.anchoredPosition = Vector2.Lerp(centerPos, endPosRight, t);
                yield return null;
            }
            shadowTransform.anchoredPosition = endPosRight;

            // 4. Transition done
            gameObject.SetActive(false);
            OnTransitionComplete?.Invoke();
        }
    }
}