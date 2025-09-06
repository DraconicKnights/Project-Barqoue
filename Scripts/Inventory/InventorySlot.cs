using ScriptObjects.Items;

namespace Inventory
{
    [System.Serializable]
    public class InventorySlot
    {
        public ItemData Item { get; private set; }
        public int Quanitity { get; private set; }

        public bool IsEmpty => Item == null;

        public void SetItem(ItemData item, int quantity)
        {
            Item = item;
            Quanitity = quantity;
        }

        public void ClearSlot()
        {
            Item = null;
            Quanitity = 0;
        }

        public void AddQuantity(int amount)
        {
            Quanitity += amount;
        }

        public bool RemoveQuantity(int amount)
        {
            Quanitity -= amount;
            if (Quanitity <= 0)
            {
                ClearSlot();
                return false;
            }

            return true;
        }
    }
}