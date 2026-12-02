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
            if (item == null || item.Config == null || _selection.IsLocked)
                return false;

            ItemSlot target = _selection.Current;

            if (target == null)
            {
                if (item.TryPickUp(_inventory))
                    return true;

                target = _inventory.Slots[0];
            }

            bool stacksIntoExisting = item.Config.Inventory.IsStackable && _inventory.Contains(item.Config);

            if (!target.IsEmpty && !stacksIntoExisting && !TryDrop(target, replacedItemPlacement))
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
            if (slot == null || slot.IsEmpty)
                return false;

            if (_factory.Spawn(slot.Item.Config, slot.Item.Count, placement) == null)
                return false;

            return _inventory.ClearSlot(slot);
        }
    }
}
