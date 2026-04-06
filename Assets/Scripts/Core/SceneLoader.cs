using UnityEngine;
using UnityEngine.SceneManagement;

namespace DreamFarm.Core
{
    /// <summary>
    /// 场景加载器 - 简化场景管理
    /// </summary>
    public static class SceneLoader
    {
        public const string Boot = "Boot";
        public const string MainMenu = "MainMenu";
        public const string Game = "Game";
        public const string Farm = "Farm";
        public const string Town = "Town";

        public static void LoadScene(string sceneName, bool additive = false)
        {
            if (additive)
            {
                SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);
            }
            else
            {
                SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
            }
        }

        public static void LoadBoot() => LoadScene(Boot);
        public static void LoadMainMenu() => LoadScene(MainMenu);
        public static void LoadGame() => LoadScene(Game);
    }
}
