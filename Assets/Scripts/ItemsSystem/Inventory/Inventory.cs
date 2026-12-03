using System;
using System.Collections.Generic;

namespace Altr.ItemsSystem
{
    public sealed class Inventory
    {
        private readonly List<ItemSlot> _slots;

        public IReadOnlyList<ItemSlot> Slots => _slots;

        public event Action<ItemSlot> SlotChanged;

        public Inventory(int slotsCount)
        {
            if (slotsCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(slotsCount), "Инвентарю нужен хотя бы один слот");

            _slots = new List<ItemSlot>(slotsCount);

            for (int i = 0; i < slotsCount; i++)
                _slots.Add(new ItemSlot(i));
        }

        public ItemSlot GetSlot(int slotId) => _slots.Find(s => s.SlotId == slotId);

        internal bool OwnsSlot(ItemSlot slot) => _slots.Contains(slot);

        public int GetCount(ItemConfig config)
        {
            if (config == null)
                return 0;

            int total = 0;

            foreach (ItemSlot slot in _slots)
            {
                if (!slot.IsEmpty && slot.Item.Config == config)
                    total += slot.Item.Count;
            }

            return total;
        }

        public bool Contains(ItemConfig config, int count = 1) => GetCount(config) >= count;

        public bool TryAdd(ItemConfig config, int count = 1, int? preferredSlotId = null)
        {
            if (config == null || count <= 0)
                return false;

            ItemSlot preferredSlot = preferredSlotId.HasValue ? GetSlot(preferredSlotId.Value) : null;

            return config.Inventory.IsStackable
                ? TryAddStackable(config, count, preferredSlot)
                : TryAddNonStackable(config, count, preferredSlot);
        }

        public bool TryRemove(ItemConfig config, int count = 1)
        {
            if (config == null || count <= 0 || GetCount(config) < count)
                return false;

            int left = count;

            foreach (ItemSlot slot in _slots)
            {
                if (slot.IsEmpty || slot.Item.Config != config)
                    continue;

                int removed = Math.Min(left, slot.Item.Count);
                RemoveFromSlot(slot, removed);
                left -= removed;

                if (left <= 0)
                    break;
            }

            return true;
        }

        public bool RemoveFromSlot(ItemSlot slot, int count = 1)
        {
            if (!OwnsSlot(slot) || slot.IsEmpty || count <= 0)
                return false;

            slot.Item.RemoveCount(count);

            if (slot.Item.Count <= 0)
                slot.Clear();

            NotifySlotChanged(slot);
            return true;
        }

        public bool ClearSlot(ItemSlot slot)
        {
            if (!OwnsSlot(slot) || slot.IsEmpty)
                return false;

            slot.Clear();
            NotifySlotChanged(slot);
            return true;
        }

        internal bool Restore(int slotId, ItemConfig config, int count)
        {
            ItemSlot slot = GetSlot(slotId);

            if (slot == null || config == null || count <= 0)
                return false;

            slot.SetItem(new ItemData(config, count));
            NotifySlotChanged(slot);
            return true;
        }

        private bool TryAddStackable(ItemConfig config, int count, ItemSlot preferredSlot)
        {
            ItemSlot target = FindSlotWith(config);

            if (target != null)
            {
                target.Item.AddCount(count);
                NotifySlotChanged(target);
                return true;
            }

            target = preferredSlot is { IsEmpty: true } ? preferredSlot : FindEmptySlot();

            if (target == null)
                return false;

            target.SetItem(new ItemData(config, count));
            NotifySlotChanged(target);
            return true;
        }

        private bool TryAddNonStackable(ItemConfig config, int count, ItemSlot preferredSlot)
        {
            var targets = new List<ItemSlot>(count);

            if (preferredSlot is { IsEmpty: true })
                targets.Add(preferredSlot);

            foreach (ItemSlot slot in _slots)
            {
                if (targets.Count >= count)
                    break;

                if (slot.IsEmpty && slot != preferredSlot)
                    targets.Add(slot);
            }

            if (targets.Count < count)
                return false;

            foreach (ItemSlot slot in targets)
            {
                slot.SetItem(new ItemData(config, 1));
                NotifySlotChanged(slot);
            }

            return true;
        }

        private ItemSlot FindEmptySlot() => _slots.Find(s => s.IsEmpty);

        private ItemSlot FindSlotWith(ItemConfig config) => _slots.Find(s => !s.IsEmpty && s.Item.Config == config);

        private void NotifySlotChanged(ItemSlot slot) => SlotChanged?.Invoke(slot);
    }
}
