using System;
using System.Collections.Generic;
using UnityEngine;

namespace Altr.ItemsSystem
{
    public class HeldItem : MonoBehaviour
    {
        [Header("View")]
        [Tooltip("Модель предмета. Включается, когда предмет выбран, и выключается, когда нет. Сам объект при этом остаётся активным, чтобы модули продолжали работать")]
        [SerializeField] private GameObject _model;

        [Header("Modules")]
        [Tooltip("Модули использования (ПКМ). Нажатие получает первый модуль, вернувший true")]
        [SerializeField] private List<ItemInteractionModule> _interactionModules = new();
        [Tooltip("Модули атаки (ЛКМ). Нажатие получают все модули")]
        [SerializeField] private List<ItemAttackModule> _attackModules = new();

        private Inventory _inventory;
        private ItemInteractionModule _pressedInteractionModule;
        private bool _isAttackPressed;

        public ItemSlot Slot { get; private set; }
        public ItemConfig Config { get; private set; }
        public ItemData Item => Slot?.Item;
        public bool IsBusy { get; private set; }
        public bool IsCurrent { get; private set; }
        public bool CanAttack => _attackModules.Count > 0;

        public event Action OnShown;
        public event Action OnHidden;
        public event Action<bool> OnBusyStateChanged;
        public event Action HoldStarted;
        public event Action<float> HoldProgressChanged;
        public event Action HoldFinished;

        internal void Init(ItemSlot slot, Inventory inventory)
        {
            Slot = slot;
            Config = slot.Item.Config;
            _inventory = inventory;

            foreach (ItemInteractionModule module in _interactionModules)
                module.Init(this);

            foreach (ItemAttackModule module in _attackModules)
                module.Init(this);
        }

        internal void Show()
        {
            IsCurrent = true;
            SetModelActive(true);
            OnShown?.Invoke();
        }

        internal void Hide()
        {
            InteractReleased();
            AttackReleased();

            IsCurrent = false;
            SetModelActive(false);
            OnHidden?.Invoke();
        }

        internal bool InteractPressed()
        {
            foreach (ItemInteractionModule module in _interactionModules)
            {
                if (!module.OnInteractPressed())
                    continue;

                _pressedInteractionModule = module;
                return true;
            }

            return false;
        }

        internal void InteractReleased()
        {
            ItemInteractionModule module = _pressedInteractionModule;
            _pressedInteractionModule = null;

            if (module != null)
                module.OnInteractReleased();
        }

        internal bool AttackPressed()
        {
            if (!CanAttack)
                return false;

            _isAttackPressed = true;

            foreach (ItemAttackModule module in _attackModules)
                module.OnAttackPressed();

            return true;
        }

        internal void AttackReleased()
        {
            if (!_isAttackPressed)
                return;

            _isAttackPressed = false;

            foreach (ItemAttackModule module in _attackModules)
                module.OnAttackReleased();
        }

        public bool RemoveFromInventory(int count = 1) => _inventory.RemoveFromSlot(Slot, count);

        public void SetBusy(bool value)
        {
            if (IsBusy == value)
                return;

            IsBusy = value;
            OnBusyStateChanged?.Invoke(value);
        }

        internal void RaiseHoldStarted() => HoldStarted?.Invoke();
        internal void RaiseHoldProgressChanged(float normalized) => HoldProgressChanged?.Invoke(normalized);
        internal void RaiseHoldFinished() => HoldFinished?.Invoke();

        private void SetModelActive(bool active)
        {
            if (_model != null)
                _model.SetActive(active);
        }
    }
}
