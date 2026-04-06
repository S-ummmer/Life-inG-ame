using UnityEngine;
using DreamFarm.Data;
using DreamFarm.Core;

namespace DreamFarm.Systems.NPC
{
    /// <summary>
    /// NPC 组件
    /// </summary>
    public class NPC : MonoBehaviour
    {
        [Header("数据")]
        public NPCData data;

        [Header("状态")]
        public int friendship = 0;
        public string currentDialog;

        [Header("引用")]
        public SpriteRenderer spriteRenderer;

        public void Initialize(NPCData npcData)
        {
            data = npcData;
            friendship = 0;

            if (spriteRenderer != null && npcData.idleSprite != null)
            {
                spriteRenderer.sprite = npcData.idleSprite;
            }
        }

        public void OnMouseDown()
        {
            NPCManager.Instance?.OnNPCClicked(this);
        }

        public void ReceiveGift(string itemId)
        {
            int change = 0;

            foreach (var pref in data.giftPreferences)
            {
                if (pref.itemId == itemId)
                {
                    change = pref.friendshipChange;
                    break;
                }
            }

            // 默认礼物好感度
            if (change == 0) change = 5;

            friendship = Mathf.Clamp(friendship + change, 0, 100);

            EventBus.Publish(new NPCFriendshipChangedEvent
            {
                NpcId = data.npcId,
                NewFriendship = friendship
            });

            Debug.Log($"{data.displayName} 收到礼物，好感度：{friendship}");
        }

        public string GetGreeting()
        {
            foreach (var dialog in data.greetingDialogs)
            {
                if (friendship >= dialog.friendshipRequirement)
                {
                    return dialog.text;
                }
            }

            return data.greetingDialogs.Count > 0 ? data.greetingDialogs[0].text : "...";
        }

        public void Save(out NPCSaveData saveData)
        {
            saveData = new NPCSaveData
            {
                npcId = data.npcId,
                friendship = friendship
            };
        }
    }
}
