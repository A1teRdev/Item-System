using UnityEngine;

namespace Altr.ItemsSystem
{
    public sealed class ItemData
    {
        public ItemConfig Config { get; }
        public int Count { get; private set; }

        public bool IsStackable => Config.Inventory.IsStackable;

        public ItemData(ItemConfig config, int count)
        {
            Config = config;
            Count = count;
        }

        internal void AddCount(int value)
        {
            Count += Mathf.Max(0, value);
        }

        internal void RemoveCount(int value)
        {
            Count -= Mathf.Clamp(value, 0, Count);
        }
    }
}
