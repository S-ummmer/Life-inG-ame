#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

namespace DreamFarm.Editor
{
    public static class PlotPrefabCreator
    {
        [MenuItem("Dream Farm/Create Plot Prefab")]
        public static void CreatePlotPrefab()
        {
            GameObject plot = new GameObject("Plot");

            // 添加组件
            var spriteRenderer = plot.AddComponent<SpriteRenderer>();
            var cropRendererObj = new GameObject("Crop");
            cropRendererObj.transform.SetParent(plot.transform);
            cropRendererObj.transform.localPosition = Vector3.zero;
            var cropRenderer = cropRendererObj.AddComponent<SpriteRenderer>();
            var collider = plot.AddComponent<BoxCollider2D>();
            var plotScript = plot.AddComponent<Systems.Farm.Plot>();

            // 设置属性
            plotScript.soilRenderer = spriteRenderer;
            plotScript.cropRenderer = cropRenderer;

            // 保存预制体
            string path = "Assets/Prefabs/Plot.prefab";
            PrefabUtility.SaveAsPrefabAsset(plot, path);

            Debug.Log($"Plot 预制体已创建：{path}");
        }
    }
}
#endif
