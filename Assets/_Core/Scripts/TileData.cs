using UnityEngine;

namespace ZoombieBoy.Core {
    public enum TileType {
        Floor,
        Wall,
        Water
    }

    [CreateAssetMenu(fileName = "NewTileData", menuName = "Puzzle/Tile Data")]
    public class TileData : ScriptableObject {
        [Header("Behavior")]
        public TileType type;
        public bool block; // If true, player cannot walk here
        public bool hasFloorBelow; // If true, instantiates the default floor below this tile

        [Header("Visuals")]
        public GameObject prefab;
        public Sprite icon;
    }
}