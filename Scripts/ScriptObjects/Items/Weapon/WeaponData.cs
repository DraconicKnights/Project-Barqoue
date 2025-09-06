using UnityEngine;

namespace ScriptObjects.Items.Weapon
{
    [CreateAssetMenu(menuName = "Create/Item/Weapon", fileName = "Weapon")]
    public class WeaponData : ItemData
    {
        public float DamageOutput;
    }
}