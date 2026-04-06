using UnityEngine;
using System.IO;

namespace DreamFarm.Core
{
    /// <summary>
    /// 存档系统 - JSON 序列化
    /// </summary>
    public static class SaveSystem
    {
        private const string SAVE_FOLDER = "/saves";
        private const string DEFAULT_SLOT = "save_01.json";

        public static void Initialize()
        {
            string fullPath = Application.persistentDataPath + SAVE_FOLDER;
            if (!Directory.Exists(fullPath))
            {
                Directory.CreateDirectory(fullPath);
            }
        }

        public static void Save(SaveData data, string slotName = null)
        {
            slotName ??= DEFAULT_SLOT;
            string json = JsonUtility.ToJson(data, true);
            string path = GetSavePath(slotName);
            File.WriteAllText(path, json);
            Debug.Log($"存档已保存：{path}");
        }

        public static SaveData Load(string slotName = null)
        {
            slotName ??= DEFAULT_SLOT;
            string path = GetSavePath(slotName);

            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                return JsonUtility.FromJson<SaveData>(json);
            }

            Debug.LogWarning($"存档不存在，创建新存档：{path}");
            return CreateNewSaveData();
        }

        public static bool Exists(string slotName = null)
        {
            slotName ??= DEFAULT_SLOT;
            return File.Exists(GetSavePath(slotName));
        }

        public static void Delete(string slotName = null)
        {
            slotName ??= DEFAULT_SLOT;
            string path = GetSavePath(slotName);
            if (File.Exists(path))
            {
                File.Delete(path);
                Debug.Log($"存档已删除：{path}");
            }
        }

        private static string GetSavePath(string slotName)
        {
            return Application.persistentDataPath + SAVE_FOLDER + "/" + slotName;
        }

        private static SaveData CreateNewSaveData()
        {
            return new SaveData
            {
                player = new PlayerSaveData(),
                world = new WorldSaveData(),
                farm = new FarmSaveData(),
                shop = new ShopSaveData(),
                npcs = new System.Collections.Generic.List<NPCSaveData>(),
                pets = new System.Collections.Generic.List<PetSaveData>(),
                quests = new System.Collections.Generic.List<QuestSaveData>()
            };
        }
    }
}
