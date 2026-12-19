using System.Collections.Generic;
using UnityEngine;

namespace RunAndSteal
{
    public class CharacterManager : MonoBehaviour
    {
        [SerializeField] private MapManager mapManager;
        [SerializeField] private Transform charactersParent;

        [SerializeField] private Player player;
        [SerializeField] private Vector3Int playerSpawnCell = new(0, 0, 0);

        [SerializeField] private Guard guardPrefab;
        [SerializeField] private Vector3Int guardSpawnCell = new(10, 10, 0);

        public List<Character> ActivatedCharacters = new();

        public bool ActivateInitialCharacters()
        {
            ActivatedCharacters.Clear();

            // 初始化Player
            Vector3 playerWorldPos = mapManager.GetCellCenterWorld(playerSpawnCell);
            player.Initialize(3, playerSpawnCell, playerWorldPos);
            ActivatedCharacters.Add(player);

            // 生成初始的Guard
            Vector3 guardWorldPos = mapManager.GetCellCenterWorld(guardSpawnCell);
            Guard guard = Instantiate(guardPrefab, guardWorldPos, Quaternion.identity, charactersParent);
            guard.Initialize(3, guardSpawnCell, guardWorldPos);
            ActivatedCharacters.Add(guard);

            return true;
        }
    }
}