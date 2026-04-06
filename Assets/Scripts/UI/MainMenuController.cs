using UnityEngine;
using UnityEngine.SceneManagement;

namespace DreamFarm.UI
{
    public class MainMenuController : MonoBehaviour
    {
        public void StartGame()
        {
            // 检查是否有存档
            if (Core.SaveSystem.Exists())
            {
                // 简化：直接加载游戏场景
                SceneManager.LoadScene("Game");
                return;
            }

            SceneManager.LoadScene("Game");
        }

        public void ContinueGame()
        {
            SceneManager.LoadScene("Game");
        }

        public void Settings()
        {
            // 打开设置面板
            Debug.Log("打开设置面板");
        }

        public void Quit()
        {
            Application.Quit();
        }
    }
}
