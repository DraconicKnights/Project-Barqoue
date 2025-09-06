using System.Collections.Generic;
using Enums;
using ScriptObjects;
using ScriptObjects.Items;
using UnityEngine;

namespace Interface
{
    public interface IEntity
    {
        public string EntityName { get; }
        public EntityType EntityType { get; }
        public ItemData EquippedItem { get; }
        public List<ItemData> LootItems { get; }
        public float Health { get; }
        public float DamageOutput { get; }
        public GameObject EntityObject { get; }
        public IEntityBrain EntityBrain { get; }
        public float EntityAbilityCooldown { get; }
        
        void Initialize(EntityData entityData);
    }
}