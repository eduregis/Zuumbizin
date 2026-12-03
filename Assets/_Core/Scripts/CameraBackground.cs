using UnityEngine;

namespace ZoombieBoy.Core {
    [RequireComponent(typeof(Camera))]
    public class CameraBackground : MonoBehaviour {
        [Header("Sprites")]
        [Tooltip("The furthest layer (e.g., sky or distant mountains).")]
        [SerializeField] private Sprite skyboxSprite;

        [Tooltip("The closest layer (e.g., trees or middle ground).")]
        [SerializeField] private Sprite backgroundSprite;

        [Header("Settings")]
        [Tooltip("Distance from camera for the skybox (must be larger than background).")]
        [SerializeField] private float skyboxDistance = 50f;

        [Tooltip("Distance from camera for the background.")]
        [SerializeField] private float backgroundDistance = 20f;

        [Tooltip("The sorting layer for the backgrounds (must be behind everything else).")]
        [SerializeField] private string sortingLayer = "Default";
        [SerializeField] private int skyboxOrder = -100;
        [SerializeField] private int backgroundOrder = -90;

        private Camera cam;
        private GameObject skyboxObj;
        private GameObject backgroundObj;

        private void Start() {
            cam = GetComponent<Camera>();

            // Create Skybox layer
            if (skyboxSprite != null) {
                skyboxObj = CreateBackgroundQuad("Skybox", skyboxSprite, skyboxDistance, skyboxOrder);
            }

            // Create Background layer
            if (backgroundSprite != null) {
                backgroundObj = CreateBackgroundQuad("Background", backgroundSprite, backgroundDistance, backgroundOrder);
            }
        }

        private void LateUpdate() {
            // Make the backgrounds follow the camera's position and rotation
            if (skyboxObj != null) UpdateBackgroundPosition(skyboxObj, skyboxDistance);
            if (backgroundObj != null) UpdateBackgroundPosition(backgroundObj, backgroundDistance);
        }

        private GameObject CreateBackgroundQuad(string name, Sprite sprite, float distance, int order) {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(transform); // Parent to camera

            SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingLayerName = sortingLayer;
            sr.sortingOrder = order;

            return obj;
        }

        private void UpdateBackgroundPosition(GameObject obj, float distance) {
            // Position it straight ahead of the camera at the specified distance
            obj.transform.position = cam.transform.position + (cam.transform.forward * distance);

            // Match the camera's rotation so it's always facing it directly
            obj.transform.rotation = cam.transform.rotation;

            // Calculate scaling to ensure it fills the screen
            if (cam.orthographic) {
                // Orthographic Camera Math
                float height = cam.orthographicSize * 2f;
                float width = height * cam.aspect;

                // Get sprite world size
                float spriteWidth = obj.GetComponent<SpriteRenderer>().sprite.bounds.size.x;
                float spriteHeight = obj.GetComponent<SpriteRenderer>().sprite.bounds.size.y;

                // Scale to cover screen (preserving aspect ratio)
                float scaleY = height / spriteHeight;
                float scaleX = width / spriteWidth;
                float scale = Mathf.Max(scaleX, scaleY); // "Max" ensures it covers (doesn't leave gaps)

                obj.transform.localScale = new Vector3(scale, scale, 1f);
            } else {
                // Perspective Camera Math (Uses Field of View)
                float height = 2f * distance * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
                float width = height * cam.aspect;

                // Get sprite world size
                float spriteWidth = obj.GetComponent<SpriteRenderer>().sprite.bounds.size.x;
                float spriteHeight = obj.GetComponent<SpriteRenderer>().sprite.bounds.size.y;

                // Scale to cover screen
                float scaleY = height / spriteHeight;
                float scaleX = width / spriteWidth;
                float scale = Mathf.Max(scaleX, scaleY);

                obj.transform.localScale = new Vector3(scale, scale, 1f);
            }
        }
    }
}