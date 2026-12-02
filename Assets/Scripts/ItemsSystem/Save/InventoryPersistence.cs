using System;

namespace Altr.ItemsSystem
{
    public sealed class InventoryPersistence : IDisposable
    {
        private readonly Inventory _inventory;
        private readonly ItemsDatabase _database;
        private readonly IInventoryStorage _storage;

        private bool _isTracking;

        public InventoryPersistence(Inventory inventory, ItemsDatabase database, IInventoryStorage storage)
        {
            _inventory = inventory;
            _database = database;
            _storage = storage;
        }

        public void LoadAndTrack()
        {
            Restore(_storage.Load());

            if (_isTracking)
                return;

            _inventory.SlotChanged += OnSlotChanged;
            _isTracking = true;
        }

        public void Dispose()
        {
            if (!_isTracking)
                return;

            _inventory.SlotChanged -= OnSlotChanged;
            _isTracking = false;
        }

        private void Restore(InventorySaveData data)
        {
            if (data?.Slots == null)
                return;

            foreach (ItemSlotSave save in data.Slots)
            {
                if (save.Count <= 0 || !_database.TryGetItem(save.ItemId, out ItemConfig config))
                    continue;

                _inventory.Restore(save.SlotId, config, save.Count);
            }
        }

        private void OnSlotChanged(ItemSlot _) => _storage.Save(CreateSaveData());

        private InventorySaveData CreateSaveData()
        {
            var data = new InventorySaveData();

            foreach (ItemSlot slot in _inventory.Slots)
            {
                if (slot.IsEmpty)
                    continue;

                data.Slots.Add(new ItemSlotSave
                {
                    SlotId = slot.SlotId,
                    ItemId = slot.Item.Config.Id,
                    Count = slot.Item.Count
                });
            }

            return data;
        }
    }
}
