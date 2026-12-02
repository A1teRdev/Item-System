using UnityEngine;

namespace Altr.ItemsSystem.Demo
{
    [DefaultExecutionOrder(-1000)]
    public class DemoEntryPoint : MonoBehaviour
    {
        [Header("Configs")]
        [Tooltip("База всех предметов. Нужна для восстановления инвентаря из сохранения и для отладочного спавнера")]
        [SerializeField] private ItemsDatabase _itemsDatabase;
        [Tooltip("Количество слотов инвентаря (хотбара)")]
        [SerializeField, Min(1)] private int _slotsCount = 5;

        [Header("Player")]
        [Tooltip("Контроллер передвижения игрока")]
        [SerializeField] private FirstPersonController _player;
        [Tooltip("Контроллер предметов в руке игрока")]
        [SerializeField] private HeldItemsController _heldItems;
        [Tooltip("Подбор и выброс предметов игроком")]
        [SerializeField] private PlayerItemInteractor _itemInteractor;

        [Header("UI")]
        [Tooltip("Хотбар со слотами инвентаря")]
        [SerializeField] private HotbarView _hotbar;
        [Tooltip("Полоса прогресса удержания")]
        [SerializeField] private HoldProgressView _holdProgress;
        [Tooltip("Отладочная панель спавна предметов (F1)")]
        [SerializeField] private DebugItemSpawnPanel _debugSpawnPanel;

        private PlayerInputReader _input;
        private InventoryPersistence _inventoryPersistence;
        private HeldItemUser _heldItemUser;

        private void Awake()
        {
            var saveSystem = new SaveSystem();
            saveSystem.Load();

            _input = new PlayerInputReader();

            var inventory = new Inventory(_slotsCount);
            var selection = new SlotSelection(inventory);
            var worldItems = new WorldItemFactory();
            var transfer = new ItemTransferService(inventory, selection, worldItems);
            _inventoryPersistence = new InventoryPersistence(inventory, _itemsDatabase, new SaveSystemInventoryStorage(saveSystem));

            _player.Init(_input);
            _heldItems.Init(inventory, selection);
            _itemInteractor.Init(_input, transfer);
            _heldItemUser = new HeldItemUser(_heldItems);

            _hotbar.Init(inventory, selection);
            _holdProgress.Init(_heldItems);
            _debugSpawnPanel.Init(_itemsDatabase, inventory, worldItems);

            BindInput(selection);

            _inventoryPersistence.LoadAndTrack();

            _input.Enable();
            SetGameplayInputActive(true);
        }

        private void OnDestroy()
        {
            _heldItemUser?.Dispose();
            _inventoryPersistence?.Dispose();
            _input?.Dispose();
        }

        private void BindInput(SlotSelection selection)
        {
            _input.AttackPressed += _heldItemUser.AttackPressed;
            _input.AttackReleased += _heldItemUser.AttackReleased;
            _input.InteractPressed += _heldItemUser.InteractPressed;
            _input.InteractReleased += _heldItemUser.InteractReleased;
            _input.SlotScrolled += selection.Cycle;
            _input.SlotKeyPressed += selection.Toggle;
            _input.DebugPanelToggled += ToggleDebugPanel;
        }

        private void ToggleDebugPanel()
        {
            bool open = !_debugSpawnPanel.IsOpen;

            _debugSpawnPanel.SetOpen(open);
            SetGameplayInputActive(!open);
        }

        private void SetGameplayInputActive(bool active)
        {
            _player.SetLookEnabled(active);
            _heldItemUser.SetBlocked(!active);
            _itemInteractor.SetBlocked(!active);

            Cursor.lockState = active ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !active;
        }
    }
}
