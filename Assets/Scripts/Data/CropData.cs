using UnityEngine;
using System.Collections.Generic;

namespace DreamFarm.Data
{
    /// <summary>
    /// 作物数据 - ScriptableObject
    /// </summary>
    [CreateAssetMenu(fileName = "New Crop", menuName = "Dream Farm/Crop")]
    public class CropData : ScriptableObject
    {
        public string cropId;
        public string displayName;
        public string description;
        public Sprite icon;
        public Sprite grownSprite;

        [Header("生长设置")]
        public float growthTimeDays = 3f; // 生长所需天数
        public int harvestYieldMin = 1;
        public int harvestYieldMax = 3;

        [Header("价格设置")]
        public int seedPrice = 10;
        public int sellPrice = 25;

        [Header("季节限制")]
        public SeasonPreference seasonPreference = SeasonPreference.All;

        [Header("品质设置")]
        public QualityChance[] qualityChances;

        public enum SeasonPreference
        {
            All,
            Spring,
            Summer,
            Fall,
            Winter
        }

        [System.Serializable]
        public struct QualityChance
        {
            public int quality; // 1=普通，2=优质，3=特级
            public int chance; // 百分比
        }

        public bool CanPlantInSeason(int seasonIndex)
        {
            if (seasonPreference == SeasonPreference.All) return true;
            return (int)seasonPreference == seasonIndex;
        }
    }
}
