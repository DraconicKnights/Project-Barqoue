using System.Collections.Generic;
using Enums;
using Interface;
using ScriptObjects;
using ScriptObjects.Items;
using ScriptObjects.Items.Weapon;
using UnityEngine;

namespace Entities
{
    public class Entity : MonoBehaviour, IEntity, IDamageable
    {
        public string EntityName { get; private set; }
        public EntityType EntityType { get; private set; }
        public ItemData EquippedItem { get; private set; }
        public List<ItemData> LootItems { get; private set; }
        public float Health { get; private set; }
        public float DamageOutput { get; private set; }
        public GameObject EntityObject { get; private set; }
        public IEntityBrain EntityBrain { get; private set; }
        public float EntityAbilityCooldown { get; private set; }
        private float EntitySpecialAbilityTimer { get; set; }
        private bool EntitySpecialAbilityUsed { get; set; }

        public void Initialize(EntityData entityData)
        {
            EntityName = entityData.Name;
            EntityType = entityData.EntityType;
            EquippedItem = entityData.MainItem;
            LootItems = entityData.LootItemData;
            Health = entityData.Health;
            EntityAbilityCooldown = entityData.EntityAbilityCooldown;
            DamageOutput = entityData.DamageOutput;
            EntityObject = entityData.EntityObject;

            EntityBrain = EntityObject.GetComponent<IEntityBrain>();
        }

        private void Update()
        {
            if (EntitySpecialAbilityUsed)
            {
                EntitySpecialAbilityTimer++;
            }

            if (!(EntitySpecialAbilityTimer >= EntityAbilityCooldown)) return;
            EntitySpecialAbilityUsed = false;
            EntitySpecialAbilityTimer = 0.0f;
        }

        public void UseItem()
        {
            if (EquippedItem == null || EquippedItem.ItemObject == null) return;

            switch (EquippedItem.ItemUseType)
            {
                case ItemUseType.Weapon:
                    var weaponData = (WeaponData)EquippedItem;
                    var weapon = EquippedItem.ItemObject.GetComponent<IWeapon>();
                    weapon?.Attack(DamageOutput * weaponData.DamageOutput);
                    break;
                case ItemUseType.Support:
                    break;
                case ItemUseType.Consumable:
                    break;
                default:
                    Debug.LogWarning("Item type not recognized.");
                    break;
            }
        }
        
        
        public void Attack()
        {
            if (!EntitySpecialAbilityUsed)
            {
                EntityBrain.SpecialAbility();
                EntitySpecialAbilityUsed = true;
            }
        }

        public void Damage(float damage)
        {
            Health = -damage;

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