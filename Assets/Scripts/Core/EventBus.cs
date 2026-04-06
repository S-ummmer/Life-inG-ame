using System;
using System.Collections.Generic;

namespace DreamFarm.Core
{
    /// <summary>
    /// 全局事件总线 - 用于解耦各系统间通信
    /// </summary>
    public static class EventBus
    {
        private static readonly Dictionary<Type, List<Delegate>> _handlers = new();

        public static void Subscribe<T>(Action<T> handler)
        {
            var type = typeof(T);
            if (!_handlers.ContainsKey(type))
            {
                _handlers[type] = new List<Delegate>();
            }
            _handlers[type].Add(handler);
        }

        public static void Unsubscribe<T>(Action<T> handler)
        {
            var type = typeof(T);
            if (_handlers.ContainsKey(type))
            {
                _handlers[type].Remove(handler);
            }
        }

        public static void Publish<T>(T eventData)
        {
            var type = typeof(T);
            if (_handlers.ContainsKey(type))
            {
                var handlers = new List<Delegate>(_handlers[type]);
                foreach (var handler in handlers)
                {
                    ((Action<T>)handler)(eventData);
                }
            }
        }
    }

    // 游戏事件定义
    public struct GoldChangedEvent { public int NewAmount; }
    public struct ItemAddedEvent { public string ItemId; public int Amount; }
    public struct ItemRemovedEvent { public string ItemId; public int Amount; }
    public struct CropHarvestedEvent { public string CropId; public int Quality; }
    public struct AnimalProductCollectedEvent { public string AnimalId; public string ProductId; }
    public struct NPCFriendshipChangedEvent { public string NpcId; public int NewFriendship; }
    public struct QuestCompletedEvent { public string QuestId; }
}
