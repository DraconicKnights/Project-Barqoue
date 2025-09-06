using UnityEngine;

namespace ScriptObjects.Items.Consumable
{
    [CreateAssetMenu(menuName = "Create/Item/Consumable/Food", fileName = "Food")]
    public class FoodData : ConsumableData
    {
        public int foodRestoration;
        
        public override void Consume()
        {
            
        }
    }
}