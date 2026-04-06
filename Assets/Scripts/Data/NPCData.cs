using UnityEngine;
using System.Collections.Generic;

namespace DreamFarm.Data
{
    /// <summary>
    /// NPC 数据 - ScriptableObject
    /// </summary>
    [CreateAssetMenu(fileName = "New NPC", menuName = "Dream Farm/NPC")]
    public class NPCData : ScriptableObject
    {
        public string npcId;
        public string displayName;
        public string description;
        public Sprite portrait;
        public Sprite idleSprite;

        [Header("好感度设置")]
        public List<GiftPreference> giftPreferences = new List<GiftPreference>();

        [Header("对话")]
        public List<DialogLine> greetingDialogs = new List<DialogLine>();

        [System.Serializable]
        public struct GiftPreference
        {
            public string itemId;
            public int friendshipChange;
        }

        [System.Serializable]
        public struct DialogLine
        {
            [Multiline]
            public string text;
            public float friendshipRequirement;
        }
    }
}
