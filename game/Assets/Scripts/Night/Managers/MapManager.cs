using System;
using System.Collections.Generic;
using UnityEngine.Tilemaps;
using UnityEngine;

namespace RunAndSteal
{
    /// <summary>
    /// 目标公司
    /// </summary>
    public enum MapId
    {
        Test
    }
    
    /// <summary>
    /// 用于管理地图访问请求
    /// </summary>
    public class MapManager : MonoBehaviour
    {
        // -------属性/字段-------
        // 00. 内部嵌套类
        // 01. 常量
        // 02. 事件

        /// <summary>
        /// 事件: 目标地图加载好了
        /// </summary>
        public event Action<NightManagers> OnTargetMapReady;
        // 03. 面板配置字段

        /// <summary>
        /// 测试用地图预制件
        /// </summary>
        [Header("测试用地图预制件")] 
        [SerializeField] 
        private Grid _testMapPrefab;

        // 04. 对外属性
        // 05. 内部字段
        private Grid _currentGrid;

        // -------生命周期---------

        void OnEnable()
        {
            // ------订阅事件-------
            // 开始加载目标地图
            NightManager.Instance.OnMapLoadStart += HandleMapLoadStart;
        }
        
        void Start()
        {

        }

        void OnDisable()
        {
            // ------取消订阅-------
            NightManager.Instance.OnMapLoadStart -= HandleMapLoadStart;
        }


        // -------内部方法------

        /// <summary>
        /// 响应目标公司地图的加载
        /// </summary>
        private void HandleMapLoadStart(MapId mapId)
        {
            // 根据编号选出对应地图的Prefab
            Grid targetPrefab = GetMapPrefab(mapId);
            if (targetPrefab = null)
            {
                Debug.LogError($"找不到目标地图{mapId}资源, 请检查inspector是否已挂载", this);
                return;
            }

            // 确保不被占用
            if (_currentGrid != null)
            {
                Destroy(_currentGrid.gameObject);
            }

            // 实例化到场景, 登记在 _currentGrid
            _currentGrid = Instantiate(targetPrefab);
            Debug.Log($"已加载地图 {mapId} -> {_currentGrid.name}", this);

            // 检查数据是不是绑好了
            
            if (TileDataManager.Instance.IsInitialized == false)
            {
                Debug.LogError($"TileDataManager初始化失败!检查原因!", this);
                return;
            }

            // 通知NightManager地图准备好了
            OnTargetMapReady.Invoke(NightManagers.MapManager);
            Debug.Log("地图加载好了", this);
        }

        /// <summary>
        /// 根据地图编号返回对应预制件
        /// </summary>
        /// <param name="mapId"></param>
        /// <returns></returns>
        private Grid GetMapPrefab(MapId mapId)
        {
            switch (mapId)
            {
                case MapId.Test:
                    return _testMapPrefab;
                default:
                    return null;
            }
        }
    }
}
