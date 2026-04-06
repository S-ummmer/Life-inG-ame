using UnityEngine;
using System.Collections.Generic;
using DreamFarm.Data;
using DreamFarm.UI;

namespace DreamFarm.Systems.NPC
{
    /// <summary>
    /// NPC 管理器
    /// </summary>
    public class NPCManager : MonoBehaviour
    {
        private static NPCManager _instance;
        public static NPCManager Instance => _instance;

        [Header("引用")]
        public DialogUI dialogUI;

        private List<NPC> _npcs = new List<NPC>();

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
        }

        public void AddNPC(NPCData npcData, Vector3 position)
        {
            GameObject npcObj = new GameObject(npcData.displayName);
            npcObj.transform.position = position;

            var npc = npcObj.AddComponent<NPC>();
            var spriteRenderer = npcObj.AddComponent<SpriteRenderer>();

            npc.data = npcData;
            npc.spriteRenderer = spriteRenderer;

            if (npcData.idleSprite != null)
            {
                spriteRenderer.sprite = npcData.idleSprite;
            }

            npc.Initialize(npcData);
            _npcs.Add(npc);
        }

        public void OnNPCClicked(NPC npc)
        {
            if (dialogUI != null)
            {
                string greeting = npc.GetGreeting();
                dialogUI.ShowDialog(npc.data.displayName, greeting, npc.data.portrait);
            }
        }

        public NPC GetNPCById(string npcId)
        {
            foreach (var npc in _npcs)
            {
                if (npc.data.npcId == npcId)
                {
                    return npc;
                }
            }
            return null;
        }
    }
}
