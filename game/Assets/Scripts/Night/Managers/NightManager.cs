using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace RunAndSteal
{
    /// <summary>
    /// 所有夜间场景的Manager
    /// </summary>
    public enum NightManagers
    {
        NightManager,
        MapManager,
        CharacterManager,
    }

    /// <summary>
    /// 夜间场景总控, 负责协调各方, 决策是否推进游戏阶段
    /// </summary>
    public class NightManager : MonoBehaviour
    {
        // 0. 嵌套类型定义
        /// <summary>
        /// 整个夜间流程的各个阶段
        /// </summary>
        private enum FlowPhase
        {
            SelectionPhase,
            GameplayPhase,
            SettlementPhase
        }



        // 1. 常量

        // 2. 事件
        /// <summary>
        /// 事件: 选择阶段开始
        /// </summary>
        public event Action OnSelectionStarted;

        /// <summary>
        /// 事件: 选择阶段结束
        /// </summary>
        public event Action OnSelectionEndnd;

        /// <summary>
        /// 事件: 开始加载目标地图资源
        /// </summary>
        public event Action<MapId> OnMapLoadStart;
        /// <summary>
        /// 事件: 游玩场景加载完毕
        /// </summary>
        public event Action OnGameplayLoadFinished;


        // 3. 面板配置字段

        [SerializeField] private MapManager _mapManager;

        // 4. 对外属性



        // 5. 内部私有字段与属性

        /// <summary>
        /// 现在在夜间流程的哪个阶段
        /// </summary>
        FlowPhase CurrentPhase;

        /// <summary>
        /// 加载游玩场景时的所有有任务的Manager
        /// </summary>
        private readonly HashSet<NightManagers> _gamePlayLoadRequiredManagers = new () 
        {
            NightManagers.MapManager, 
            NightManagers.CharacterManager
        };

        /// <summary>
        /// 已完成场景加载任务的Manager名单
        /// </summary>
        private readonly HashSet<NightManagers> _gamePlayLoadReadyManagers = new ();


        // ------------- 生命周期 ----------------
        void OnEnable()
        {
            // ------事件订阅-------
            // MapManager准备好了地图资源
            if (_mapManager != null) _mapManager.OnTargetMapReady += HandleGamePlayPartFinished;
            // Character
        }

        void OnDisable()
        {
            // ------事件取消订阅--------
            if (_mapManager != null) 
            _mapManager.OnTargetMapReady -= HandleGamePlayPartFinished;
        }

        void Start()
        {
            // 夜间游玩开始
            // 假设玩家完成了选择, 现在开始加载夜间游玩场景的资源, 现在将游戏阶段直接start到游玩场景阶段
            if (CurrentPhase != FlowPhase.GameplayPhase) CurrentPhase = FlowPhase.GameplayPhase;

            // 开始加载场景
            _gamePlayLoadReadyManagers.Clear();
            StartLoadGameplayMap(MapId.Test);
            // 收到各方通知, 场景加载好了
            
        }

        // ---------------外部方法----------------
        /// <summary>
        /// 供加载游玩场景的Managers订阅的回调事件
        /// </summary>
        public void HandleGamePlayPartFinished(NightManagers manager)
        {
            _gamePlayLoadReadyManagers.Add(manager);

            if (_gamePlayLoadReadyManagers.SetEquals(_gamePlayLoadRequiredManagers))
            {
                OnGameplayLoadFinished?.Invoke();
            }
        }

        // ---------------内部方法----------------
        /// <summary>
        /// 发布通知: 开始加载夜间游玩场景的地图
        /// </summary>
        private void StartLoadGameplayMap(MapId mapId)
        {
            OnMapLoadStart?.Invoke(mapId);
        }
    }
}