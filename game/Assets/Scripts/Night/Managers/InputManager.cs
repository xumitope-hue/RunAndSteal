using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RunAndSteal
{
    public class InputManager : MonoBehaviour
    {
        [SerializeField] Camera mainCamera;
        public event Action<Vector3> OnLeftclickedworld;

        private InGamerTurn inputActions;
        public bool IsPlayerTurnInputActive { get; private set; }


        void Awake()
        {
            inputActions = new InGamerTurn();
            if (mainCamera == null) mainCamera = Camera.main;
        }

        public void ActivatePlayerTurnInput()
        {
            if (IsPlayerTurnInputActive) return;

            inputActions.PlayerTurn.Click.performed += OnClickPerformed;
            inputActions.PlayerTurn.Enable();
            IsPlayerTurnInputActive = true;
            Debug.Log("[InputController] PlayerTurn input activated.", this);
        }

        public void DeactivatePlayerTurnInput()
        {
            if (!IsPlayerTurnInputActive) return;

            inputActions.PlayerTurn.Click.performed -= OnClickPerformed;
            inputActions.PlayerTurn.Disable();
            IsPlayerTurnInputActive = false;
            Debug.Log("[InputController] PlayerTurn input activated.", this);
        }

        private void OnClickPerformed(InputAction.CallbackContext context)
        {
            if (Mouse.current == null) return;

            Vector2 screenPos = Mouse.current.position.ReadValue();
            Vector3 worldPos = mainCamera.ScreenToWorldPoint(screenPos);
            worldPos.z = 0f;

            OnLeftclickedworld?.Invoke(worldPos);

            Debug.Log($"[inputController] Left clicked at: {screenPos}", this);
        }

        private void OnDestroy()
        {
            DeactivatePlayerTurnInput();
            inputActions?.Dispose();
        }
    }
}

