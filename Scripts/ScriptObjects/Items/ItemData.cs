using Enums;
using UnityEngine;

namespace ScriptObjects.Items
{
    /// <summary>
    /// Item Data used in support with Unity's ScriptableObjects for UI creation
    /// </summary>
    public class ItemData : ScriptableObject
    {
        public string Name;
        public ItemType ItemType;
        public ItemUseType ItemUseType;
        public string Description;
        public bool IsStackable;
        public int MaxStack;
        public GameObject ItemObject;

        public bool IsWeapon() => ItemUseType == ItemUseType.Weapon;
        public bool IsSupport() => ItemUseType == ItemUseType.Support;
        public bool IsConsumable() => ItemUseType == ItemUseType.Consumable;
    }
}