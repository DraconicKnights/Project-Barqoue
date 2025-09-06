using System.Collections.Generic;
using Enums;
using ScriptObjects.Items;
using UnityEngine;

namespace ScriptObjects
{
    [CreateAssetMenu(menuName = "Create/Entity", fileName = "Entity")]
    public class EntityData : ScriptableObject
    {
        public string Name;
        public EntityType EntityType;
        public float Health;
        public float DamageOutput;
        public float EntityAbilityCooldown;
        public ItemData MainItem;
        public List<ItemData> LootItemData;
        public GameObject EntityObject;
    }
}