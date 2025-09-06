using Interface;
using UnityEngine;

namespace Items.Weapons
{
    public class BladeDagger : MonoBehaviour, IWeapon
    {
        private float _damage;
        public void Attack(float damage)
        {
            _damage = damage;
            
            Debug.Log($"Test Damage {_damage}");
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var damageableEntity = other.GetComponent<IDamageable>();
            if (damageableEntity == null) return;
            damageableEntity.Damage(_damage);
            Debug.Log($"BladeDagger hit {other.GetComponent<IEntity>().EntityName} and dealt {_damage}, Total health now: {other.GetComponent<IEntity>().Health}");
        }
    }
}