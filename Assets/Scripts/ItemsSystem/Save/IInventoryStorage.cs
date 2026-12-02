namespace Altr.ItemsSystem
{
    public interface IInventoryStorage
    {
        InventorySaveData Load();
        void Save(InventorySaveData data);
    }
}
