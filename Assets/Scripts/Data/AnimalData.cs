using UnityEngine;

namespace DreamFarm.Data
{
    /// <summary>
    /// 动物数据 - ScriptableObject
    /// </summary>
    [CreateAssetMenu(fileName = "New Animal", menuName = "Dream Farm/Animal")]
    public class AnimalData : ScriptableObject
    {
        public string animalId;
        public string displayName;
        public string description;
        public Sprite icon;
        public Sprite idleSprite;

        [Header("购买设置")]
        public int purchasePrice = 1000;

        [Header("产出设置")]
        public string productId;
        public float productIntervalDays = 1f;
        public int productAmountMin = 1;
        public int productAmountMax = 1;

        [Header("心情设置")]
        public int maxMood = 100;
        public int moodDecayPerDay = 10;
        public int moodFromFeeding = 20;
        public int moodFromInteraction = 5;
    }
}
