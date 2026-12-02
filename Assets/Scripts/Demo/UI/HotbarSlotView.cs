using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Altr.ItemsSystem.Demo
{
    public class HotbarSlotView : MonoBehaviour
    {
        [Tooltip("Айдишник слота инвентаря, который отображает эта ячейка")]
        [SerializeField, Min(0)] private int _slotId;
        [Tooltip("Иконка айтема")]
        [SerializeField] private Image _icon;
        [Tooltip("Количество айтемов. Если не айтем не стакается отключается.")]
        [SerializeField] private TMP_Text _count;
        [Tooltip("Рамка выбранного слота")]
        [SerializeField] private GameObject _selection;

        public int SlotId => _slotId;

        public void Render(ItemSlot slot)
        {
            bool hasItem = slot != null && !slot.IsEmpty;

            _icon.enabled = hasItem;
            _count.gameObject.SetActive(hasItem && slot.Item.IsStackable);

            if (!hasItem)
                return;

            _icon.sprite = slot.Item.Config.Info.Icon;
            _count.text = $"x{slot.Item.Count}";
        }

        public void SetSelected(bool selected) => _selection.SetActive(selected);
    }
}
