using ScriptObjects.Items;

namespace Interface
{
    public interface IEntityPlayer
    {
        public string Name { get; }
        public float Health { get; }
        public ItemData EquippedItem { get; }
        public InventorySystem Inventory { get; }
        public void UseItem();
    }
}