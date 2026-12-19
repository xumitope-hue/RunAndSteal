using System.Collections.Generic;
using UnityEngine.Tilemaps;
using UnityEngine;

namespace RunAndSteal
{
    public class MapManager : MonoBehaviour
    {
        public enum Layer
        {
            Ground,
            Obstacle,
            Entity
        }

        public struct GroundTileRule
        {
            public Layer LayerBelongTo;
            public bool IsAccessible;
            public int?  ApCost;
            
            public GroundTileRule(Layer layer, bool isAccessible, int? apCost)
            {
                LayerBelongTo = layer;
                IsAccessible = isAccessible;
                ApCost = isAccessible ? apCost : null;
            }
        }


        public struct ObstacleTileRule
        {
            public Layer LayerBelongTo;
            public bool CanDestruct;
            public int? ApCost;
            
            public ObstacleTileRule(Layer layer, bool canDestruct, int? apCost)
            {
                LayerBelongTo = layer;
                CanDestruct = canDestruct;
                ApCost = canDestruct ? apCost : null;
            }
        }

        public struct EntityTileRule
        {
            public Layer LayerBelongTo;
            public bool IsInteractive;
            public int?  ApCost;
            
            public EntityTileRule(Layer layer, bool isInteractive, int? apCost)
            {
                LayerBelongTo = layer;
                IsInteractive = isInteractive;
                ApCost = isInteractive ? apCost : null;
            }
        }

        // 声明地图和瓦片
        // 地图及各层级
        [SerializeField] private Grid Grid;

        // Ground层
        [SerializeField] private Tilemap Ground;
            // ground层瓦片
        [SerializeField] private TileBase NormalTerrian;
        [SerializeField] private TileBase BrokenTerrian;

        // Obstacle层
        [SerializeField] private Tilemap Obstacle;
            // Obstable层瓦片
        [SerializeField] private TileBase HighExteriorWall;
        [SerializeField] private TileBase BuildingWall;
        [SerializeField] private TileBase BuildingWindow;

        // Entity层
        [SerializeField] private Tilemap Entity;
            // Entity层瓦片
        [SerializeField] private TileBase ABoxOfGoods;


        private Dictionary<TileBase, GroundTileRule> groundRules = new();
        private Dictionary<TileBase, ObstacleTileRule> obstacleRules = new();
        private Dictionary<TileBase, EntityTileRule> entityRules = new();


        // 第一层的瓦片
        GroundTileRule NormalTerrainData = new(Layer.Ground, true, 1);
        GroundTileRule BrokenTerrainData = new(Layer.Ground, true, 2);

        // 第二层的瓦片
        ObstacleTileRule HighExteriorWallData = new(Layer.Obstacle, false, null);
        ObstacleTileRule BuildingWallData = new(Layer.Obstacle, false, null);
        ObstacleTileRule BuildingWindowData = new(Layer.Obstacle, true, 1);

        // 第三层的瓦片
        EntityTileRule ABoxOfGoodsData = new(Layer.Entity, true, 1);

       

        public void Awake()
        {
            RegisterRule(groundRules, NormalTerrian, NormalTerrainData);
            RegisterRule(groundRules, BrokenTerrian, BrokenTerrainData);

            RegisterRule(obstacleRules, HighExteriorWall, HighExteriorWallData);
            RegisterRule(obstacleRules, BuildingWindow, BuildingWindowData);
            RegisterRule(obstacleRules, BuildingWall, BuildingWallData);

            RegisterRule(entityRules, ABoxOfGoods, ABoxOfGoodsData);
        }

        private static void RegisterRule<T>(Dictionary<TileBase, T> dict, TileBase tile, T rule)
        {
            if (tile != null) dict[tile] = rule;
        }

        public bool TryGetApCost(Vector3Int targetCell, out int totalApCost)
        {
            totalApCost = 0;

            // 1. Ground 层：必须有合法且可通行的地面
            TileBase groundTile = Ground.GetTile(targetCell);
            if (groundTile == null
                || !groundRules.TryGetValue(groundTile, out var groundRule)
                || !groundRule.IsAccessible
                || !groundRule.ApCost.HasValue)
            {
                return false;
            }
            totalApCost += groundRule.ApCost.Value;

            // 2. Obstacle 层：没有瓦片直接跳过；有瓦片则检查是否可破坏
            TileBase obstacleTile = Obstacle.GetTile(targetCell);
            if (obstacleTile != null)
            {
                if (!obstacleRules.TryGetValue(obstacleTile, out var obstacleRule)
                    || !obstacleRule.CanDestruct
                    || !obstacleRule.ApCost.HasValue)
                {
                    totalApCost = 0;
                    return false;
                }
                totalApCost += obstacleRule.ApCost.Value;
            }

            // 3. Entity 层（按需决定是否计入移动消耗）
            TileBase entityTile = Entity.GetTile(targetCell);
            if (entityTile != null && entityRules.TryGetValue(entityTile, out var entityRule))
            {
                if (entityRule.IsInteractive && entityRule.ApCost.HasValue)
                {
                    totalApCost += entityRule.ApCost.Value;
                }
            }

            return true;
        }

        public Vector3 GetCellCenterWorld(Vector3Int cell)
        {
            return Grid.GetCellCenterWorld(cell);
        }
    }
}
