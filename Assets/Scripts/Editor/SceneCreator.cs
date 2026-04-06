#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace DreamFarm.Editor
{
    public static class SceneCreator
    {
        [MenuItem("Dream Farm/Create Boot Scene")]
        public static void CreateBootScene()
        {
            CreateScene("Boot");
        }

        [MenuItem("Dream Farm/Create MainMenu Scene")]
        public static void CreateMainMenuScene()
        {
            CreateScene("MainMenu");
        }

        [MenuItem("Dream Farm/Create Game Scene")]
        public static void CreateGameScene()
        {
            CreateScene("Game");
        }

        [MenuItem("Dream Farm/Create All Scenes")]
        public static void CreateAllScenes()
        {
            CreateBootScene();
            CreateMainMenuScene();
            CreateGameScene();
            Debug.Log("所有场景已创建！");
        }

        private static void CreateScene(string sceneName)
        {
            string path = $"Assets/Scenes/{sceneName}.unity";

            // 检查是否已存在
            if (System.IO.File.Exists(path))
            {
                Debug.Log($"场景 {sceneName} 已存在");
                return;
            }

            // 创建新场景
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
            scene.name = sceneName;

            // 添加 GameInitializer 到 Boot 场景
            if (sceneName == "Boot")
            {
                GameObject initializer = new GameObject("GameInitializer");
                initializer.AddComponent<GameInitializer>();
            }

            // 添加 Main Camera
            GameObject camera = new GameObject("Main Camera");
            camera.AddComponent<Camera>();
            camera.tag = "MainCamera";

            // 保存场景
            EditorSceneManager.SaveScene(scene, path);
            Debug.Log($"场景已创建：{path}");
        }
    }
}
#endif
