using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace RunAndSteal
{
    /// <summary>
    /// 通用瓦片规则基类: 用于普通地板
    /// </summary>
    [CreateAssetMenu(fileName = "NewTileData", menuName = "RunAndSteal/TileData/Base Tile Data", order = 0)]
    public class TileData : ScriptableObject
    {
        // 面板配置字段
        [Header("归属与映射")]
        [SerializeField] protected TileLayer _layer = TileLayer.Ground;
        [SerializeField] protected string _tileName = "Normal";
        [SerializeField] protected TileBase[] _tiles;

        [Header("基础通行与视野规则")]
        [SerializeField] protected bool _isWalkable = true;
        [SerializeField, Min(1)] protected int _walkApCost = 1;
        [SerializeField] protected bool
        _blocksSight = false;

        // 对外只读属性
        /// <summary>
        /// 这个瓦片类型属于哪个层级
        /// </summary>
        public TileLayer Layer => _layer;
        /// <summary>
        /// 使用同一套数据的瓦片类型的统称
        /// </summary>
        public string TileName => _tileName;
        /// <summary>
        /// 属于这个瓦片类型的所有瓦片
        /// </summary>
        public IReadOnlyList<TileBase> Tiles => _tiles;
        /// <summary>
        /// 这个瓦片类型是否可通行
        /// </summary>
        public bool IsWalkable => _isWalkable;
        /// <summary>
        /// 从**相邻格子**移动至该瓦片类型所在的格子需要消耗的行动力点数
        /// </summary>
        public int WalkApCost => _walkApCost;
        /// <summary>
        /// 该瓦片是否遮挡视线
        /// </summary>
        public bool BlocksSight => _blocksSight;

        // 引擎编辑器生命周期
        /// <summary>
        /// 新建资产或在Inspector点击Reset时调用
        /// </summary>
        protected virtual void Reset()
        {
            _layer = TileLayer.Ground;
            _isWalkable = true;
            _walkApCost = 1;
            _blocksSight = false;
        }

        /// <summary>
        /// 保证瓦片规则是否合法
        /// </summary>
        protected virtual void OnValidate()
        {
            // 底层规则: 
            if (_walkApCost < 1)
            {
                _walkApCost = 1;
            }
        }
    }
}
