using UnityEngine;

namespace Altr.ItemsSystem
{
    public sealed class WorldItemFactory
    {
        public WorldPickupItem Spawn(ItemConfig config, int amount, in DropPlacement placement)
        {
            WorldPickupItem prefab = config != null ? config.WorldView.PickupPrefab : null;

            if (prefab == null)
            {
                Debug.LogWarning($"{nameof(WorldItemFactory)}: у предмета '{(config != null ? config.name : "null")}' не задан WorldView.PickupPrefab", config);
                return null;
            }

            WorldPickupItem item = Object.Instantiate(prefab, placement.Position, placement.Rotation);
            item.Init(config, amount);

            if (placement.Impulse != Vector3.zero && item.TryGetComponent(out Rigidbody body))
                body.AddForce(placement.Impulse, ForceMode.Impulse);

            return item;
        }
    }
}
