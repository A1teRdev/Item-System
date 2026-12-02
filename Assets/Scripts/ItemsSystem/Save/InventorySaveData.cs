using System;
using System.Collections.Generic;

namespace Altr.ItemsSystem
{
    [Serializable]
    public class InventorySaveData
    {
        public List<ItemSlotSave> Slots = new();
    }

    [Serializable]
    public class ItemSlotSave
    {
        public int SlotId;
        public string ItemId;
        public int Count;
    }
}
