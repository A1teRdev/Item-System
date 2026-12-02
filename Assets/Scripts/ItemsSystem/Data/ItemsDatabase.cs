using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

namespace Altr.ItemsSystem
{
    [CreateAssetMenu(fileName = "ItemsDatabase", menuName = "Altr/Items/Items Database")]
    public class ItemsDatabase : ScriptableObject
    {
        [Tooltip("Все предметы игры. Поиск по айдишникам используется при загрузке сейвов")]
        [SerializeField] private List<ItemConfig> _items = new();

        private Dictionary<string, ItemConfig> _itemsById;

        public IReadOnlyList<ItemConfig> Items => _items;

        public ItemConfig GetItem(string id)
        {
            TryGetItem(id, out ItemConfig item);
            return item;
        }

        public bool TryGetItem(string id, out ItemConfig item)
        {
            item = null;

            if (string.IsNullOrEmpty(id))
                return false;

            EnsureCache();
            return _itemsById.TryGetValue(id, out item);
        }

        private void OnEnable()
        {
            _itemsById = null;
        }

        private void EnsureCache()
        {
            if (_itemsById != null)
                return;

            _itemsById = new Dictionary<string, ItemConfig>(_items.Count);

            foreach (ItemConfig item in _items)
            {
                if (item == null)
                    continue;

                if (string.IsNullOrEmpty(item.Id))
                {
                    Debug.LogWarning($"{nameof(ItemsDatabase)}: у предмета '{item.name}' пустой Id", item);
                    continue;
                }

                if (!_itemsById.TryAdd(item.Id, item))
                    Debug.LogWarning($"{nameof(ItemsDatabase)}: дубликат Id '{item.Id}' у '{item.name}'", item);
            }
        }

#if UNITY_EDITOR
        [Tooltip("Папка, из которой кнопка автозаполнения собирает все ItemConfig")]
        [SerializeField] private string _configsFolder = "Assets/Configs/Items";

        private void OnValidate()
        {
            _itemsById = null;
        }

        [Button("Собрать предметы из папки")]
        private void CollectItems()
        {
            string[] guids = UnityEditor.AssetDatabase.FindAssets($"t:{nameof(ItemConfig)}", new[] { _configsFolder });

            _items.Clear();

            foreach (string guid in guids)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                var item = UnityEditor.AssetDatabase.LoadAssetAtPath<ItemConfig>(path);

                if (item != null)
                    _items.Add(item);
            }

            _itemsById = null;
            UnityEditor.EditorUtility.SetDirty(this);
            UnityEditor.AssetDatabase.SaveAssetIfDirty(this);

            Debug.Log($"{nameof(ItemsDatabase)}: найдено предметов — {_items.Count}");
        }
#endif
    }
}
