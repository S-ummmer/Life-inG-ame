using UnityEngine;
using DreamFarm.Core;

namespace DreamFarm.Systems.Farm
{
    /// <summary>
    /// 作物实例数据
    /// </summary>
    public class Crop
    {
        public Data.CropData data;
        public float growthProgress;
        public int quality;
        public bool needsWater;
        public bool needsPestControl;

        public bool IsReadyToHarvest => growthProgress >= 1f;

        public Crop(Data.CropData data)
        {
            this.data = data;
            growthProgress = 0f;
            quality = 1;
            needsWater = true;
            needsPestControl = false;
        }
    }
}
