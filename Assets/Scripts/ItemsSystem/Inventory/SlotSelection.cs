using System;

namespace Altr.ItemsSystem
{
    public sealed class SlotSelection
    {
        private readonly Inventory _inventory;

        public ItemSlot Current { get; private set; }
        public bool IsLocked { get; private set; }

        public event Action<ItemSlot> CurrentChanged;
        public event Action<bool> LockChanged;

        public SlotSelection(Inventory inventory)
        {
            _inventory = inventory;
        }

        public void Toggle(int slotId)
        {
            if (IsLocked)
                return;

            ItemSlot slot = _inventory.GetSlot(slotId);

            if (slot != null)
                SetCurrent(Current == slot ? null : slot);
        }

        public void Cycle(int direction)
        {
            if (IsLocked || direction == 0)
                return;

            var slots = _inventory.Slots;
            int count = slots.Count;
            int step = Math.Sign(direction);

            int index = Current != null
                ? ((IndexOf(Current) + step) % count + count) % count
                : step > 0 ? 0 : count - 1;

            SetCurrent(slots[index]);
        }

        public void Deselect()
        {
            if (!IsLocked)
                SetCurrent(null);
        }

        public void SetLocked(bool locked)
        {
            if (IsLocked == locked)
                return;

            IsLocked = locked;
            LockChanged?.Invoke(locked);
        }

        private int IndexOf(ItemSlot slot)
        {
            var slots = _inventory.Slots;

            for (int i = 0; i < slots.Count; i++)
            {
                if (slots[i] == slot)
                    return i;
            }

            return -1;
        }

        private void SetCurrent(ItemSlot slot)
        {
            if (Current == slot)
                return;

            Current = slot;
            CurrentChanged?.Invoke(Current);
        }
    }
}
