using UnityEngine;

namespace ZoombieBoy.Core {
    public enum TileType { Floor, Wall, Water, PortableItem, PushableItem }
    public enum MapLayer { Scenario, Object }

    [CreateAssetMenu(fileName = "NewTileData", menuName = "Puzzle/Tile Data")]
    public class TileData : ScriptableObject {
        [Header("Behavior")]
        public TileType type;
        public MapLayer mapLayer;
        public bool block;

        [Header("Scenario Settings")]
        public bool isPlaceableArea = true;
        public bool hasFloorBelow; // If true, places the Default Floor under this scenario tile

        [Header("Portable Item Settings")]
        public bool placeableInWater;
        public bool walkway; // If placed in water, It does allow walking

        [Header("Pushable Settings")]
        public bool isPushable;

        [Header("Visuals")]
        public GameObject prefab;
        public Sprite icon;
    }
}