using System;
using UnityEngine;

namespace Altr.ItemsSystem
{
    public class WorldPickupItem : MonoBehaviour
    {
        [Tooltip("Конфиг айтема. Заполняется вручную для айтемов расставленных на сцене либо задаётся через Init при спавне")]
        [SerializeField] private ItemConfig _config;
        [Tooltip("Сколько штук предмета лежит в этом предмете")]
        [SerializeField, Min(1)] private int _amount = 1;

        public ItemConfig Config => _config;
        public int Amount => _amount;

        public event Action<WorldPickupItem> PickedUp;

        public void Init(ItemConfig config, int amount)
        {
            _config = config;
            _amount = amount;
        }

        public bool TryPickUp(Inventory inventory, int? preferredSlotId = null)
        {
            if (!_config)
            {
                Debug.LogError($"{nameof(WorldPickupItem)} '{name}': конфиг не прокинут", this);
                return false;
            }

            if (!inventory.TryAdd(_config, _amount, preferredSlotId))
                return false;

            PickedUp?.Invoke(this);

            Destroy(gameObject);
            return true;
        }
    }
}
