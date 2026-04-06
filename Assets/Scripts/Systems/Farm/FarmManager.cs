using UnityEngine;
using System.Collections.Generic;
using DreamFarm.Core;

namespace DreamFarm.Systems.Farm
{
    /// <summary>
    /// 农场管理器 - 管理所有土地块
    /// </summary>
    public class FarmManager : MonoBehaviour
    {
        private static FarmManager _instance;
        public static FarmManager Instance => _instance;

        [Header("土地设置")]
        public int farmWidth = 5;
        public int farmHeight = 5;
        public Plot plotPrefab;
        public Transform plotsParent;

        private Plot[,] _plots;
        private Dictionary<Vector2Int, Plot> _plotMap = new();

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
        }

        private void Start()
        {
            InitializeFarm();
        }

        private void InitializeFarm()
        {
            _plots = new Plot[farmWidth, farmHeight];

            for (int x = 0; x < farmWidth; x++)
            {
                for (int y = 0; y < farmHeight; y++)
                {
                    CreatePlot(x, y);
                }
            }
        }

        private void CreatePlot(int x, int y)
        {
            if (plotPrefab == null)
            {
                Debug.LogWarning("Plot Prefab 未设置，无法创建土地块");
                return;
            }

            Vector3 position = new Vector3(x * 2f, y * 2f, 0);
            Plot plot = Instantiate(plotPrefab, position, Quaternion.identity, plotsParent);
            plot.gridX = x;
            plot.gridY = y;

            _plots[x, y] = plot;
            _plotMap[new Vector2Int(x, y)] = plot;
        }

        public void OnPlotClicked(Plot plot)
        {
            if (plot.isPlanted)
            {
                if (plot.IsReadyToHarvest)
                {
                    HarvestCrop(plot);
                }
                else if (plot.needsWater)
                {
                    WaterPlot(plot);
                }
            }
        }

        public void PlantSeed(Plot plot, CropData crop)
        {
            if (!plot.isPlanted)
            {
                plot.Plant(crop);
            }
        }

        public void WaterPlot(Plot plot)
        {
            plot.Water();
        }

        public void HarvestCrop(Plot plot)
        {
            int yield = plot.Harvest();
            Debug.Log($"收获作物：{plot.currentCrop.displayName} x{yield}");
        }

        public Plot GetPlot(int x, int y)
        {
            if (x >= 0 && x < farmWidth && y >= 0 && y < farmHeight)
            {
                return _plots[x, y];
            }
            return null;
        }
    }
}
