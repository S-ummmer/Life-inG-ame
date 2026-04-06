using System;
using System.Collections.Generic;

namespace DreamFarm.Core
{
    [Serializable]
    public class SaveData
    {
        public string version = "1.0";
        public PlayerSaveData player = new();
        public WorldSaveData world = new();
        public FarmSaveData farm = new();
        public ShopSaveData shop = new();
        public List<NPCSaveData> npcs = new();
        public List<PetSaveData> pets = new();
        public List<QuestSaveData> quests = new();
    }

    [Serializable]
    public class PlayerSaveData
    {
        public string name = "玩家";
        public int gold = 1000;
        public int stamina = 100;
        public string sceneName = "Farm";
        public float x = 0f;
        public float y = 0f;
    }

    [Serializable]
    public class WorldSaveData
    {
        public int day = 1;
        public int season = 0; // 0=Spring, 1=Summer, 2=Fall, 3=Winter
        public float time = 8f;
    }

    [Serializable]
    public class FarmSaveData
    {
        public List<PlotSaveData> plots = new();
        public List<AnimalSaveData> animals = new();
    }

    [Serializable]
    public class PlotSaveData
    {
        public int x;
        public int y;
        public string cropId;
        public float growthProgress;
        public bool needsWater;
        public bool needsPestControl;
        public int soilLevel;
    }

    [Serializable]
    public class AnimalSaveData
    {
        public string animalId;
        public int mood;
        public float nextProductTime;
    }

    [Serializable]
    public class ShopSaveData
    {
        public List<InventoryItemSaveData> inventory = new();
        public Dictionary<string, int> prices = new();
        public List<string> employees = new();
        public int shopLevel = 1;
    }

    [Serializable]
    public class InventoryItemSaveData
    {
        public string itemId;
        public int amount;
    }

    [Serializable]
    public class NPCSaveData
    {
        public string npcId;
        public int friendship;
    }

    [Serializable]
    public class PetSaveData
    {
        public string petId;
        public int mood;
    }

    [Serializable]
    public class QuestSaveData
    {
        public string questId;
        public bool isCompleted;
        public int progress;
    }
}
