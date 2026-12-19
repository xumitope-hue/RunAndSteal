using UnityEngine;

namespace RunAndSteal
{
    public class GameManager : MonoBehaviour
    {
        // 整个游戏有哪些场景?
        public enum RoundPhase
        {
            RoundPreparing,
            PlayerTurn,
            EnemyTurn
        }

        [SerializeField] private CharacterManager characterManager;
        [SerializeField] private InputManager inputManager;

        public int TotalRound;
        public RoundPhase CurrentPhase { get; private set; }

        void Start()
        {
            // 告知CharacterManager完成人物初始化
            bool charactersRaeady = characterManager.ActivateInitialCharacters();

            if (!charactersRaeady)
            {
                Debug.Log("Fail to start the round", this);
                return;
            }

            // CM回复
            if (charactersRaeady)
            {
                Debug.Log("Initial Characters are ready.", this);
            }

            // 回合开始
            TotalRound = 0;
            StartRound();
        }

        private void StartRound()
        {
            TotalRound += 1;

            CurrentPhase = RoundPhase.RoundPreparing;
            bool RoundPrepared = BookedEventActivate();

            if (!RoundPrepared)
            {
                
                Debug.Log("Failed to prepare the round.", this);
                return;
            }

            if (RoundPrepared)
            {
                Debug.Log("RoundPrepared", this);
                bool PlayerRoundStart = StartPlayerRound();
            }
        }

        private bool BookedEventActivate()
        {
            return true;
        }

        private bool StartPlayerRound()
        {
            if (inputManager == null)
            {
                Debug.LogError("InputManager is not assigned!", this);
                return false;
            }

            CurrentPhase = RoundPhase.PlayerTurn;
            inputManager.ActivatePlayerTurnInput();
            Debug.Log($"Round {TotalRound}: Player turn Start.", this);
            return true;
        }
    }
}