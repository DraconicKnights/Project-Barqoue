using System.Collections.Generic;
using Enums;
using Interface;
using ScriptObjects.Items;
using ScriptObjects.Items.Consumable;
using ScriptObjects.Items.Support;
using ScriptObjects.Items.Weapon;
using UnityEngine;

namespace Player
{
    /// <summary>
    /// Player Entity
    /// Implments IDamageable for use of being damageable
    /// </summary>
    public class PlayerEntity : MonoBehaviour, IDamageable, IEntityPlayer
    {
        public string Name { get; private set; }
        public float Health { get; private set; }
        public ItemData EquippedItem { get; private set; }
        public InventorySystem Inventory { get; private set; }

        [SerializeField] private float maxHealth = 100f;

        private void Awake()
        {
            Health = maxHealth;
            Inventory = gameObject.GetComponent<InventorySystem>();
        }

        public void UseItem()
        {
            if (EquippedItem == null || EquippedItem.ItemObject == null)
            {
                Debug.LogWarning("No item equipped or item is invalid.");
                return;
            }

            switch (EquippedItem.ItemUseType)
            {
                case ItemUseType.Weapon:
                    var weaponData = (WeaponData)EquippedItem;
                    var weapon = EquippedItem.ItemObject.GetComponent<IWeapon>();
                    weapon?.Attack(weaponData.DamageOutput);
                    break;

                case ItemUseType.Consumable:
                    var consumable = (ConsumableData)EquippedItem;
                    consumable.Consume();
                    Inventory.RemoveItem(EquippedItem, 1); 
                    break;

                case ItemUseType.Support:
                    var support = (SupportData)EquippedItem;
                    break;

                default:
                    Debug.LogWarning("Item type not recognized.");
                    break;
            }
        }
        
        public bool AddItemToInventory(ItemData item, int quantity = 1)
        {
            var success = Inventory.AddItem(item, quantity);
            if (success)
            {
                Debug.Log($"{item.Name} added to inventory.");
            }
            else
            {
                Debug.LogWarning("Failed to add item to inventory.");
            }
            return success;
        }

        public bool RemoveItemFromInventory(ItemData item, int quantity = 1)
        {
            var success = Inventory.RemoveItem(item, quantity);
            if (success)
            {
                Debug.Log($"{item.Name} removed from inventory.");
            }
            else
            {
                Debug.LogWarning("Failed to remove item from inventory.");
            }
            return success;
        }

        public List<ItemData> GetInventoryItems()
        {
            return Inventory.GetAllItems();
        }
        
        private void EquipItem(ItemData item)
        {
            if (item == null)
            {
                return;
            }

            if (!Inventory.GetAllItems().Contains(item))
            {
                return;
            }

            EquippedItem = item;
        }
        
        public void Damage(float damage)
        {
            Health -= damage;
            if (Health <= 0)
            {
                Kill();
            }
        }

        private void Kill()
        {
            Destroy(gameObject);
        }
    }
}