#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using DreamFarm.Data;

namespace DreamFarm.Editor
{
    public static class SampleDataCreator
    {
        [MenuItem("Dream Farm/Create Sample Crop Data")]
        public static void CreateSampleCropData()
        {
            // 创建萝卜
            CreateCrop(
                "Radish",
                "萝卜",
                "一种常见的根茎类蔬菜",
                2f,     // 生长时间 2 天
                10,     // 种子价格
                25,     // 售价
                1, 3,   // 产量 1-3
                CropData.SeasonPreference.All
            );

            // 创建白菜
            CreateCrop(
                "Cabbage",
                "白菜",
                "常见的叶菜类蔬菜",
                3f,     // 生长时间 3 天
                15,     // 种子价格
                35,     // 售价
                1, 3,   // 产量 1-3
                CropData.SeasonPreference.Spring
            );

            // 创建草莓
            CreateCrop(
                "Strawberry",
                "草莓",
                "甜美的红色浆果",
                5f,     // 生长时间 5 天
                20,     // 种子价格
                50,     // 售价
                2, 4,   // 产量 2-4
                CropData.SeasonPreference.Spring
            );

            // 创建玉米
            CreateCrop(
                "Corn",
                "玉米",
                "金黄色的谷物",
                4f,     // 生长时间 4 天
                15,     // 种子价格
                35,     // 售价
                2, 5,   // 产量 2-5
                CropData.SeasonPreference.Summer
            );

            Debug.Log("示例作物数据已创建！");
        }

        [MenuItem("Dream Farm/Create Sample Animal Data")]
        public static void CreateSampleAnimalData()
        {
            // 创建鸡
            CreateAnimal(
                "Chicken",
                "鸡",
                "会下蛋的家禽",
                500,        // 购买价格
                "egg",      // 产出物 ID
                1f,         // 产出周期 1 天
                1, 1        // 产出数量
            );

            // 创建牛
            CreateAnimal(
                "Cow",
                "牛",
                "产奶的家畜",
                2000,       // 购买价格
                "milk",     // 产出物 ID
                3f,         // 产出周期 3 天
                1, 2        // 产出数量
            );

            // 创建羊
            CreateAnimal(
                "Sheep",
                "羊",
                "产毛的家畜",
                2500,       // 购买价格
                "wool",     // 产出物 ID
                5f,         // 产出周期 5 天
                1, 1        // 产出数量
            );

            Debug.Log("示例动物数据已创建！");
        }

        [MenuItem("Dream Farm/Create All Sample Data")]
        public static void CreateAllSampleData()
        {
            CreateSampleCropData();
            CreateSampleAnimalData();
            Debug.Log("所有示例数据已创建！");
        }

        private static void CreateCrop(string fileName, string displayName, string description,
            float growthTime, int seedPrice, int sellPrice, int yieldMin, int yieldMax,
            CropData.SeasonPreference season)
        {
            string path = $"Assets/Data/Crops/{fileName}.asset";

            if (AssetDatabase.LoadAssetAtPath<CropData>(path) != null)
            {
                Debug.Log($"作物 {fileName} 已存在");
                return;
            }

            CropData crop = ScriptableObject.CreateInstance<CropData>();
            crop.cropId = fileName.ToLower();
            crop.displayName = displayName;
            crop.description = description;
            crop.growthTimeDays = growthTime;
            crop.seedPrice = seedPrice;
            crop.sellPrice = sellPrice;
            crop.harvestYieldMin = yieldMin;
            crop.harvestYieldMax = yieldMax;
            crop.seasonPreference = season;

            AssetDatabase.CreateAsset(crop, path);
            Debug.Log($"创建作物：{path}");
        }

        private static void CreateAnimal(string fileName, string displayName, string description,
            int purchasePrice, string productId, float productInterval, int amountMin, int amountMax)
        {
            string path = $"Assets/Data/Animals/{fileName}.asset";

            if (AssetDatabase.LoadAssetAtPath<AnimalData>(path) != null)
            {
                Debug.Log($"动物 {fileName} 已存在");
                return;
            }

            AnimalData animal = ScriptableObject.CreateInstance<AnimalData>();
            animal.animalId = fileName.ToLower();
            animal.displayName = displayName;
            animal.description = description;
            animal.purchasePrice = purchasePrice;
            animal.productId = productId;
            animal.productIntervalDays = productInterval;
            animal.productAmountMin = amountMin;
            animal.productAmountMax = amountMax;

            AssetDatabase.CreateAsset(animal, path);
            Debug.Log($"创建动物：{path}");
        }
    }
}
#endif
