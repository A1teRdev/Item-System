using System;
using System.Collections.Generic;
using UnityEngine;

namespace Altr.ItemsSystem
{
    public class HeldItemsController : MonoBehaviour
    {
        [Tooltip("Место в которое кладётся предмет в руке")]
        [SerializeField] private Transform _itemsRoot;

        private readonly Dictionary<int, HeldItem> _items = new();

        private Inventory _inventory;
        private SlotSelection _selection;

        public HeldItem CurrentItem { get; private set; }

        public event Action<HeldItem> CurrentItemChanged;

        public void Init(Inventory inventory, SlotSelection selection)
        {
            _inventory = inventory;
            _selection = selection;

            _inventory.SlotChanged += OnSlotChanged;
            _selection.CurrentChanged += OnCurrentSlotChanged;

            foreach (ItemSlot slot in _inventory.Slots)
                OnSlotChanged(slot);

            OnCurrentSlotChanged(_selection.Current);
        }

        private void OnDestroy()
        {
            if (_inventory != null)
                _inventory.SlotChanged -= OnSlotChanged;

            if (_selection != null)
                _selection.CurrentChanged -= OnCurrentSlotChanged;

            if (CurrentItem != null)
                CurrentItem.OnBusyStateChanged -= OnCurrentItemBusyChanged;
        }

        private void OnSlotChanged(ItemSlot slot)
        {
            if (_items.TryGetValue(slot.SlotId, out HeldItem existing))
            {
                if (!slot.IsEmpty && existing.Config == slot.Item.Config)
                    return;

                DestroyHeldItem(slot.SlotId, existing);
            }

            if (!slot.IsEmpty)
                CreateHeldItem(slot);
        }

        private void CreateHeldItem(ItemSlot slot)
        {
            HandItemViewSettings handView = slot.Item.Config.HandView;

            if (handView.HeldPrefab == null)
            {
                Debug.LogWarning($"{nameof(HeldItemsController)}: у предмета '{slot.Item.Config.name}' не задан HandView.HeldPrefab", slot.Item.Config);
                return;
            }

            HeldItem item = Instantiate(handView.HeldPrefab, _itemsRoot);
            handView.TransformInHand?.ApplyTo(item.transform);

            item.Init(slot, _inventory);
            _items.Add(slot.SlotId, item);

            if (_selection.Current == slot)
                SetCurrentItem(item);
            else
                item.Hide();
        }

        private void DestroyHeldItem(int slotId, HeldItem item)
        {
            _items.Remove(slotId);

            if (CurrentItem == item)
                SetCurrentItem(null);

            Destroy(item.gameObject);
        }

        private void OnCurrentSlotChanged(ItemSlot slot)
        {
            HeldItem item = null;

            if (slot != null)
                _items.TryGetValue(slot.SlotId, out item);

            SetCurrentItem(item);
        }

        private void SetCurrentItem(HeldItem item)
        {
            if (CurrentItem == item)
                return;

            if (CurrentItem != null)
            {
                CurrentItem.OnBusyStateChanged -= OnCurrentItemBusyChanged;
                CurrentItem.Hide();
            }

            CurrentItem = item;

            if (CurrentItem != null)
            {
                CurrentItem.OnBusyStateChanged += OnCurrentItemBusyChanged;
                CurrentItem.Show();
            }

            _selection.SetLocked(CurrentItem != null && CurrentItem.IsBusy);
            CurrentItemChanged?.Invoke(CurrentItem);
        }

        private void OnCurrentItemBusyChanged(bool isBusy) => _selection.SetLocked(isBusy);
    }
}
