using UnityEngine;
using DreamFarm.Data;
using DreamFarm.Core;

namespace DreamFarm.Systems.Farm
{
    /// <summary>
    /// 土地块组件 - 管理单块土地的种植、生长、收获
    /// </summary>
    public class Plot : MonoBehaviour
    {
        [Header("位置")]
        public int gridX;
        public int gridY;

        [Header("状态")]
        public bool isPlanted;
        public bool needsWater;
        public bool needsPestControl;
        public int soilLevel = 1;

        [Header("作物")]
        public CropData currentCrop;
        public float growthProgress; // 0-1
        public int cropQuality = 1; // 1=普通，2=优质，3=特级

        [Header("引用")]
        public SpriteRenderer soilRenderer;
        public SpriteRenderer cropRenderer;

        // 状态
        private bool _isWatered;

        // 属性
        public bool IsReadyToHarvest => isPlanted && growthProgress >= 1f;

        private void Update()
        {
            if (isPlanted && currentCrop != null)
            {
                UpdateGrowth();
            }
        }

        private void UpdateGrowth()
        {
            // 土地等级影响生长速度
            float growthMultiplier = 1f + (soilLevel - 1) * 0.2f;

            // 需要浇水时生长停止
            if (needsWater)
            {
                growthMultiplier = 0f;
            }

            // 每天增长进度
            float dailyGrowth = 1f / currentCrop.growthTimeDays;
            growthProgress += dailyGrowth * growthMultiplier * Time.deltaTime / (24f * 60f * 60f);

            // 更新显示
            if (cropRenderer != null)
            {
                cropRenderer.sprite = GetCropSpriteForGrowth();
            }
        }

        private Sprite GetCropSpriteForGrowth()
        {
            if (currentCrop == null || currentCrop.grownSprite == null) return null;
            return currentCrop.grownSprite;
        }

        public void Plant(CropData crop)
        {
            if (isPlanted) return;

            isPlanted = true;
            currentCrop = crop;
            growthProgress = 0f;
            needsWater = true;
            _isWatered = false;

            if (cropRenderer != null && crop.icon != null)
            {
                cropRenderer.sprite = crop.icon;
            }

            Debug.Log($"种植了 {crop.displayName}");
        }

        public void Water()
        {
            needsWater = false;
            _isWatered = true;
            Debug.Log("土地已浇水");
        }

        public void ApplyPesticide()
        {
            needsPestControl = false;
            Debug.Log("已施用农药");
        }

        public void UpgradeSoil()
        {
            soilLevel = Mathf.Min(soilLevel + 1, 3);
            Debug.Log($"土地升级至等级 {soilLevel}");
        }

        public int Harvest()
        {
            if (!IsReadyToHarvest) return 0;

            int yield = Random.Range(currentCrop.harvestYieldMin, currentCrop.harvestYieldMax + 1);

            // 发布事件
            EventBus.Publish(new CropHarvestedEvent
            {
                CropId = currentCrop.cropId,
                Quality = cropQuality
            });

            // 重置土地
            ResetPlot();

            Debug.Log($"收获 {yield}x {currentCrop.displayName} (品质：{cropQuality})");
            return yield;
        }

        private void ResetPlot()
        {
            isPlanted = false;
            currentCrop = null;
            growthProgress = 0f;
            needsWater = false;
            needsPestControl = false;

            if (cropRenderer != null)
            {
                cropRenderer.sprite = null;
            }
        }

        public void OnMouseDown()
        {
            FarmManager.Instance?.OnPlotClicked(this);
        }

        public void Save(out PlotSaveData data)
        {
            data = new PlotSaveData
            {
                x = gridX,
                y = gridY,
                cropId = currentCrop?.cropId,
                growthProgress = growthProgress,
                needsWater = needsWater,
                needsPestControl = needsPestControl,
                soilLevel = soilLevel
            };
        }

        public void Load(PlotSaveData data)
        {
            gridX = data.x;
            gridY = data.y;
            needsWater = data.needsWater;
            needsPestControl = data.needsPestControl;
            soilLevel = data.soilLevel;
            growthProgress = data.growthProgress;
        }
    }
}
