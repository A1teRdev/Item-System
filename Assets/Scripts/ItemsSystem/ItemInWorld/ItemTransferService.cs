namespace Altr.ItemsSystem
{
    public sealed class ItemTransferService
    {
        private readonly Inventory _inventory;
        private readonly SlotSelection _selection;
        private readonly WorldItemFactory _factory;

        public ItemTransferService(Inventory inventory, SlotSelection selection, WorldItemFactory factory)
        {
            _inventory = inventory;
            _selection = selection;
            _factory = factory;
        }

        public bool TryPickUp(WorldPickupItem item, in DropPlacement replacedItemPlacement)
        {
            if (item == null || item.Config == null || item.Amount <= 0 || _selection.IsLocked)
                return false;

            bool isStackable = item.Config.Inventory.IsStackable;

            if (isStackable && _inventory.Contains(item.Config))
                return item.TryPickUp(_inventory);

            ItemSlot target = _selection.Current;

            if (!_inventory.OwnsSlot(target) || (!isStackable && item.Amount > 1))
                return false;

            if (!target.IsEmpty && !TryDrop(target, replacedItemPlacement))
                return false;

            return item.TryPickUp(_inventory, target.SlotId);
        }

        public bool TryDropCurrent(in DropPlacement placement)
        {
            if (_selection.IsLocked)
                return false;

            return TryDrop(_selection.Current, placement);
        }

        private bool TryDrop(ItemSlot slot, in DropPlacement placement)
        {
            if (!_inventory.OwnsSlot(slot) || slot.IsEmpty)
                return false;

            if (_factory.Spawn(slot.Item.Config, slot.Item.Count, placement) == null)
                return false;

            return _inventory.ClearSlot(slot);
        }
    }
}
