using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Altr.ItemsSystem.Demo
{
    public sealed class PlayerInputReader : IDisposable
    {
        private readonly DemoInput _actions = new();

        public Vector2 Move => _actions.Player.Move.ReadValue<Vector2>();
        public Vector2 Look => _actions.Player.Look.ReadValue<Vector2>();

        public event Action AttackPressed;
        public event Action AttackReleased;
        public event Action InteractPressed;
        public event Action InteractReleased;
        public event Action PickUpPressed;
        public event Action DropPressed;
        public event Action<int> SlotScrolled;
        public event Action<int> SlotKeyPressed;
        public event Action DebugPanelToggled;

        public PlayerInputReader()
        {
            DemoInput.PlayerActions player = _actions.Player;

            player.Attack.performed += OnAttackPerformed;
            player.Attack.canceled += OnAttackCanceled;
            player.Interact.performed += OnInteractPerformed;
            player.Interact.canceled += OnInteractCanceled;
            player.PickUp.performed += OnPickUpPerformed;
            player.Drop.performed += OnDropPerformed;
            player.ScrollSlots.performed += OnScrollPerformed;
            player.SelectSlot.performed += OnSelectSlotPerformed;
            player.ToggleDebugPanel.performed += OnToggleDebugPanelPerformed;
        }

        public void Enable() => _actions.Player.Enable();
        public void Disable() => _actions.Player.Disable();

        public void Dispose()
        {
            DemoInput.PlayerActions player = _actions.Player;

            player.Attack.performed -= OnAttackPerformed;
            player.Attack.canceled -= OnAttackCanceled;
            player.Interact.performed -= OnInteractPerformed;
            player.Interact.canceled -= OnInteractCanceled;
            player.PickUp.performed -= OnPickUpPerformed;
            player.Drop.performed -= OnDropPerformed;
            player.ScrollSlots.performed -= OnScrollPerformed;
            player.SelectSlot.performed -= OnSelectSlotPerformed;
            player.ToggleDebugPanel.performed -= OnToggleDebugPanelPerformed;

            _actions.Dispose();
        }

        private void OnAttackPerformed(InputAction.CallbackContext _) => AttackPressed?.Invoke();
        private void OnAttackCanceled(InputAction.CallbackContext _) => AttackReleased?.Invoke();
        private void OnInteractPerformed(InputAction.CallbackContext _) => InteractPressed?.Invoke();
        private void OnInteractCanceled(InputAction.CallbackContext _) => InteractReleased?.Invoke();
        private void OnPickUpPerformed(InputAction.CallbackContext _) => PickUpPressed?.Invoke();
        private void OnDropPerformed(InputAction.CallbackContext _) => DropPressed?.Invoke();
        private void OnToggleDebugPanelPerformed(InputAction.CallbackContext _) => DebugPanelToggled?.Invoke();

        private void OnSelectSlotPerformed(InputAction.CallbackContext context)
        {
            if (context.ReadValueAsButton() && int.TryParse(context.control.name, out int key) && key > 0)
                SlotKeyPressed?.Invoke(key - 1);
        }

        private void OnScrollPerformed(InputAction.CallbackContext context)
        {
            float value = context.ReadValue<float>();

            if (!Mathf.Approximately(value, 0f))
                SlotScrolled?.Invoke(value > 0f ? 1 : -1);
        }
    }
}
