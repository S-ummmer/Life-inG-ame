using UnityEngine;

namespace DreamFarm.Data
{
    /// <summary>
    /// 物品数据 - ScriptableObject
    /// </summary>
    [CreateAssetMenu(fileName = "New Item", menuName = "Dream Farm/Item")]
    public class ItemData : ScriptableObject
    {
        public string itemId;
        public string displayName;
        public string description;
        public Sprite icon;
        public int maxStack = 99;
        public ItemType type;
        public int basePrice;

        public enum ItemType
        {
            Seed,
            Crop,
            AnimalProduct,
            Tool,
            Consumable,
            Gift,
            Material
        }
    }
}
