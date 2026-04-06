using UnityEngine;
using UnityEngine.SceneManagement;
using DreamFarm.Core;

namespace DreamFarm.Core
{
    /// <summary>
    /// 游戏初始化器 - 管理场景加载和游戏启动
    /// </summary>
    public class GameInitializer : MonoBehaviour
    {
        private void Start()
        {
            // 初始化存档系统
            SaveSystem.Initialize();

            // 加载主菜单
            SceneManager.LoadScene("MainMenu");
        }
    }
}
