using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace RunAndSteal
{
    public class TileDataManager : Manager<TileDataManager>
    {
        // 面板配置字段

        /// <summary>
        /// 地图数据总表
        /// </summary>
        [Header("地图数据总表")]
        [SerializeField]
        private List<TileData> _tileDataList = new();

        // 对外属性


        public bool IsInitialized { get; private set; }

        // 内部字段

        /// <summary>
        /// 将美术资源和瓦片数据绑定
        /// </summary>
        private readonly Dictionary<TileBase, TileData> _tileLookup = new();

        // ------生命周期------

        private void Awake()
        {
            BuildTileLookup();
        }

        // ------对外方法------



        // ------内部方法------

        /// <summary>
        /// 开局建表, 为瓦片资产配置数据
        /// </summary>
        private void BuildTileLookup()
        {
            // 防呆
            _tileLookup.Clear();
            IsInitialized = false;

            for (int i = 0; i < _tileDataList.Count; i++)
            {
                // 取出列表里的一个数据类
                TileData data = _tileDataList[i];
                if (data == null || data.Tiles == null)
                {
                    continue;
                }

                // 将其中的每一个瓦片取出来, 分别绑上对应数据
                for (int j = 0; j < data.Tiles.Count; j++)
                {
                    TileBase tile = data.Tiles[j];
                    if (tile == null)
                    {
                        continue;
                    }

                    if (_tileLookup.ContainsKey(tile))
                    {
                        Debug.LogWarning($"瓦片{tile.name}在多个TileData中重复配置, 后者{data.name}将被忽略!", data);
                        continue;
                    }

                    _tileLookup.Add(tile, data);
                }
            }

            IsInitialized = true;
        }
    }
}