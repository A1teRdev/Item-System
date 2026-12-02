namespace Altr.ItemsSystem
{
    public sealed class ItemSlot
    {
        public int SlotId { get; }
        public ItemData Item { get; private set; }
        public bool IsEmpty => Item == null;

        public ItemSlot(int slotId)
        {
            SlotId = slotId;
        }

        internal void SetItem(ItemData item) => Item = item;
        internal void Clear() => Item = null;
    }
}
