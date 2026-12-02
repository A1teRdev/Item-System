using System.Collections.Generic;
using UnityEngine;

namespace Altr.ItemsSystem.Demo
{
    public class HotbarView : MonoBehaviour
    {
        [Tooltip("Ячейки хотбара. Каждая знает свой Id слота инвентаря")]
        [SerializeField] private List<HotbarSlotView> _slots = new();
        [Tooltip("Группа ячеек. Становится полупрозрачной, пока смена слота заблокирована")]
        [SerializeField] private CanvasGroup _canvasGroup;
        [Tooltip("Прозрачность хотбара во время блокировки")]
        [SerializeField, Range(0f, 1f)] private float _lockedAlpha = 0.5f;

        private Inventory _inventory;
        private SlotSelection _selection;

        public void Init(Inventory inventory, SlotSelection selection)
        {
            _inventory = inventory;
            _selection = selection;

            _inventory.SlotChanged += OnSlotChanged;
            _selection.CurrentChanged += OnCurrentSlotChanged;
            _selection.LockChanged += OnLockChanged;

            foreach (HotbarSlotView view in _slots)
                view.Render(_inventory.GetSlot(view.SlotId));

            OnCurrentSlotChanged(_selection.Current);
            OnLockChanged(_selection.IsLocked);
        }

        private void OnDestroy()
        {
            if (_inventory != null)
                _inventory.SlotChanged -= OnSlotChanged;

            if (_selection == null)
                return;

            _selection.CurrentChanged -= OnCurrentSlotChanged;
            _selection.LockChanged -= OnLockChanged;
        }

        private void OnSlotChanged(ItemSlot slot)
        {
            foreach (HotbarSlotView view in _slots)
            {
                if (view.SlotId == slot.SlotId)
                    view.Render(slot);
            }
        }

        private void OnCurrentSlotChanged(ItemSlot current)
        {
            foreach (HotbarSlotView view in _slots)
                view.SetSelected(current != null && current.SlotId == view.SlotId);
        }

        private void OnLockChanged(bool locked) => _canvasGroup.alpha = locked ? _lockedAlpha : 1f;
    }
}
