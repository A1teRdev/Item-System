using System;
using NaughtyAttributes;
using UnityEngine;

namespace Altr.ItemsSystem
{
    [CreateAssetMenu(fileName = "ItemConfig", menuName = "Altr/Items/Item Config")]
    public class ItemConfig : ScriptableObject
    {
        [field: Tooltip("Айдишник айтема, юзается в сохранениях, генерится автоматически")]
        [field: SerializeField, ReadOnly] public string Id { get; private set; }

        [field: Header("Common")]
        [field: Tooltip("Общая инфа для UI")]
        [field: SerializeField] public ItemInfo Info { get; private set; }

        [field: Header("Inventory")]
        [field: Tooltip("Поведение айтема в инвентаре")]
        [field: SerializeField] public InventoryItemSettings Inventory { get; private set; }

        [field: Header("World View")]
        [field: Tooltip("Представление в мире")]
        [field: SerializeField] public WorldItemViewSettings WorldView { get; private set; }

        [field: Header("Hand View")]
        [field: Tooltip("Представление в руке")]
        [field: SerializeField] public HandItemViewSettings HandView { get; private set; }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (string.IsNullOrEmpty(Id))
                AssignNewId();
        }

        [Button("Сгенерить айдишник")]
        private void AssignNewId()
        {
            Id = Guid.NewGuid().ToString();
            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif
    }

    [Serializable]
    public struct ItemInfo
    {
        [field: Tooltip("Название")]
        [field: SerializeField] public string Name { get; private set; }

        [field: Tooltip("Описание")]
        [field: SerializeField, TextArea] public string Description { get; private set; }

        [field: Tooltip("Спрайт")]
        [field: SerializeField, ShowAssetPreview] public Sprite Icon { get; private set; }
    }

    [Serializable]
    public struct InventoryItemSettings
    {
        [field: Tooltip("Стакаемость")]
        [field: SerializeField] public bool IsStackable { get; private set; }
    }

    [Serializable]
    public struct WorldItemViewSettings
    {
        [field: Tooltip("Префаб представления в мире")]
        [field: SerializeField] public WorldPickupItem PickupPrefab { get; private set; }
    }

    [Serializable]
    public struct HandItemViewSettings
    {
        [field: Tooltip("Префаб представления в руке")]
        [field: SerializeField] public HeldItem HeldPrefab { get; private set; }

        [field: Tooltip("Локальное положение в руке")]
        [field: SerializeField] public HandTransform TransformInHand { get; private set; }
    }

    [Serializable]
    public class HandTransform
    {
        [field: Tooltip("Локальная позиция")]
        [field: SerializeField] public Vector3 LocalPosition { get; private set; }

        [field: Tooltip("Локальный поворот (в эйлерах)")]
        [field: SerializeField] public Vector3 LocalRotation { get; private set; }

        [field: Tooltip("Локальный скейл")]
        [field: SerializeField] public Vector3 LocalScale { get; private set; } = Vector3.one;

        public void ApplyTo(Transform target)
        {
            target.localPosition = LocalPosition;
            target.localRotation = Quaternion.Euler(LocalRotation);
            target.localScale = LocalScale;
        }
    }
}
