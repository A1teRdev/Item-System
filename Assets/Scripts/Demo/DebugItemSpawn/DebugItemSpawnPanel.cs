using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Altr.ItemsSystem.Demo
{
    public class DebugItemSpawnPanel : MonoBehaviour
    {
        [Header("UI")]
        [Tooltip("Корень панели. Включается и выключается по F1")]
        [SerializeField] private GameObject _root;
        [Tooltip("Префаб кнопки предмета")]
        [SerializeField] private DebugItemSpawnButton _buttonPrefab;
        [Tooltip("Контейнер, в который создаются кнопки (с LayoutGroup)")]
        [SerializeField] private Transform _buttonsContainer;
        [Tooltip("Кнопка переключения режима спавна")]
        [SerializeField] private Button _modeButton;
        [Tooltip("Подпись текущего режима спавна")]
        [SerializeField] private TMP_Text _modeLabel;

        [Header("Spawn")]
        [Tooltip("Точка, перед которой спавнится предмет (камера игрока)")]
        [SerializeField] private Transform _spawnPoint;
        [Tooltip("Расстояние от точки спавна вперёд, м")]
        [SerializeField, Min(0f)] private float _spawnDistance = 1.5f;
        [Tooltip("Сколько штук предмета выдаётся за одно нажатие")]
        [SerializeField, Min(1)] private int _spawnAmount = 1;

        private Inventory _inventory;
        private WorldItemFactory _factory;
        private bool _spawnToInventory;

        public bool IsOpen => _root.activeSelf;

        public void Init(ItemsDatabase database, Inventory inventory, WorldItemFactory factory)
        {
            _inventory = inventory;
            _factory = factory;

            foreach (ItemConfig item in database.Items)
            {
                if (item != null)
                    Instantiate(_buttonPrefab, _buttonsContainer).Init(item, Spawn);
            }

            _modeButton.onClick.AddListener(ToggleMode);
            RefreshModeLabel();
            SetOpen(false);
        }

        public void SetOpen(bool open) => _root.SetActive(open);

        private void OnDestroy()
        {
            _modeButton.onClick.RemoveListener(ToggleMode);
        }

        private void Spawn(ItemConfig item)
        {
            if (_spawnToInventory)
            {
                if (!_inventory.TryAdd(item, _spawnAmount))
                    Debug.LogWarning($"{nameof(DebugItemSpawnPanel)}: в инвентаре нет места для '{item.name}'", this);

                return;
            }

            Vector3 position = _spawnPoint.position + _spawnPoint.forward * _spawnDistance;
            _factory.Spawn(item, _spawnAmount, new DropPlacement(position, Quaternion.identity, Vector3.zero));
        }

        private void ToggleMode()
        {
            _spawnToInventory = !_spawnToInventory;
            RefreshModeLabel();
        }

        private void RefreshModeLabel() =>
            _modeLabel.text = _spawnToInventory ? "Spawn to: Inventory" : "Spawn to: World";
    }
}
