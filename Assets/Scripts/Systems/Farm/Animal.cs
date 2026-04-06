using UnityEngine;
using DreamFarm.Data;
using DreamFarm.Core;

namespace DreamFarm.Systems.Farm
{
    /// <summary>
    /// 动物组件 - 管理单个动物的状态、产出、心情
    /// </summary>
    public class Animal : MonoBehaviour
    {
        [Header("数据")]
        public AnimalData data;

        [Header("状态")]
        public int mood = 100;
        public float timeToNextProduct = 1f;
        public bool isReadyForProduct;
        public bool isFed;

        [Header("引用")]
        public SpriteRenderer spriteRenderer;

        private void Update()
        {
            if (data == null) return;

            UpdateProductTimer();
            UpdateMood();
        }

        private void UpdateProductTimer()
        {
            if (!isReadyForProduct)
            {
                timeToNextProduct -= Time.deltaTime;

                if (timeToNextProduct <= 0)
                {
                    isReadyForProduct = true;
                    Debug.Log($"{data.displayName} 可以收集产品了!");
                }
            }
        }

        private void UpdateMood()
        {
            // 心情自然衰减
            if (!isFed)
            {
                mood -= data.moodDecayPerDay * Time.deltaTime / (24f * 60f * 60f);
            }

            mood = Mathf.Clamp(mood, 0, data.maxMood);
        }

        public void Initialize(AnimalData animalData)
        {
            data = animalData;
            mood = animalData.maxMood;
            timeToNextProduct = animalData.productIntervalDays;
            isFed = false;
            isReadyForProduct = false;

            if (spriteRenderer != null && animalData.idleSprite != null)
            {
                spriteRenderer.sprite = animalData.idleSprite;
            }
        }

        public void Feed()
        {
            if (data == null) return;

            isFed = true;
            mood += data.moodFromFeeding;
            mood = Mathf.Clamp(mood, 0, data.maxMood);

            Debug.Log($"{data.displayName} 被喂食了，心情：{mood}");
        }

        public void Interact()
        {
            if (data == null) return;

            mood += data.moodFromInteraction;
            mood = Mathf.Clamp(mood, 0, data.maxMood);

            Debug.Log($"{data.displayName} 被抚摸，心情：{mood}");
        }

        public void CollectProduct()
        {
            if (!isReadyForProduct) return;

            // 计算产量基于心情
            int baseAmount = Random.Range(data.productAmountMin, data.productAmountMax + 1);
            float moodMultiplier = mood / 100f;
            int finalAmount = Mathf.Max(1, Mathf.RoundToInt(baseAmount * moodMultiplier));

            // 发布事件
            EventBus.Publish(new AnimalProductCollectedEvent
            {
                AnimalId = data.animalId,
                ProductId = data.productId
            });

            // 重置产出计时器
            timeToNextProduct = data.productIntervalDays;
            isReadyForProduct = false;

            Debug.Log($"收集 {data.displayName} 的产品：{data.productId} x{finalAmount}");
        }

        public int GetProductQuality()
        {
            if (mood >= 91) return 3; // 特级
            if (mood >= 61) return 2; // 优质
            if (mood >= 31) return 1; // 普通
            return 0; // 无产出
        }

        public void Save(out AnimalSaveData data)
        {
            data = new AnimalSaveData
            {
                animalId = this.data.animalId,
                mood = mood,
                nextProductTime = timeToNextProduct
            };
        }

        public void Load(AnimalSaveData data)
        {
            mood = data.mood;
            timeToNextProduct = data.nextProductTime;
        }

        public void OnMouseDown()
        {
            AnimalManager.Instance?.OnAnimalClicked(this);
        }
    }
}
