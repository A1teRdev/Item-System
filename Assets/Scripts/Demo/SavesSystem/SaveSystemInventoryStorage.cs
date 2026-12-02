namespace Altr.ItemsSystem.Demo
{
    public sealed class SaveSystemInventoryStorage : IInventoryStorage
    {
        private readonly SaveSystem _saveSystem;

        public SaveSystemInventoryStorage(SaveSystem saveSystem)
        {
            _saveSystem = saveSystem;
        }

        public InventorySaveData Load() => _saveSystem.Data.Inventory;

        public void Save(InventorySaveData data)
        {
            _saveSystem.Data.Inventory = data;
            _saveSystem.Save();
        }
    }
}
