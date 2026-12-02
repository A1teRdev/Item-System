using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Altr.ItemsSystem.Demo
{
    public class DebugItemSpawnButton : MonoBehaviour
    {
        [Tooltip("Кнопка спавна")]
        [SerializeField] private Button _button;
        [Tooltip("Иконка предмета")]
        [SerializeField] private Image _icon;
        [Tooltip("Название предмета")]
        [SerializeField] private TMP_Text _label;

        private ItemConfig _item;
        private Action<ItemConfig> _onClicked;

        public void Init(ItemConfig item, Action<ItemConfig> onClicked)
        {
            _item = item;
            _onClicked = onClicked;

            _icon.sprite = item.Info.Icon;
            _icon.enabled = item.Info.Icon != null;
            _label.text = string.IsNullOrEmpty(item.Info.Name) ? item.name : item.Info.Name;

            _button.onClick.AddListener(OnClicked);
        }

        private void OnDestroy()
        {
            _button.onClick.RemoveListener(OnClicked);
        }

        private void OnClicked() => _onClicked?.Invoke(_item);
    }
}
