using UnityEngine;

namespace ZoombieBoy.Core {
    // Added Goal to the enum
    public enum TileType { Floor, Wall, Water, PortableItem, PushableItem, Goal }
    public enum MapLayer { Scenario, Object }

    [CreateAssetMenu(fileName = "NewTileData", menuName = "Puzzle/Tile Data")]
    public class TileData : ScriptableObject {
        [Header("Behavior")]
        public TileType type;
        public MapLayer mapLayer;
        public bool block;

        [Header("Scenario Settings")]
        public bool isPlaceableArea = true;
        public bool hasFloorBelow;

        [Header("Portable Item Settings")]
        public bool placeableInWater;
        public bool walkway;

        [Header("Pushable Settings")]
        public bool isPushable;

        [Header("Visuals")]
        public GameObject prefab;
        public Sprite icon;
    }
}