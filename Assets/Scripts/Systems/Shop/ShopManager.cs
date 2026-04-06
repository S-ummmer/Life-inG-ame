using UnityEngine;
using System.Collections.Generic;
using DreamFarm.Core;

namespace DreamFarm.Systems.Shop
{
    /// <summary>
    /// 超市管理器 - 管理货架、库存、顾客、销售
    /// </summary>
    public class ShopManager : MonoBehaviour
    {
        private static ShopManager _instance;
        public static ShopManager Instance => _instance;

        [Header("商店设置")]
        public int shopLevel = 1;
        public int maxShelves = 5;

        [Header("引用")]
        public List<ShopShelf> shelves = new List<ShopShelf>();

        [Header("库存")]
        public Dictionary<string, int> inventory = new Dictionary<string, int>();
        public Dictionary<string, int> prices = new Dictionary<string, int>();

        [Header("员工")]
        public List<string> employees = new List<string>();

        private float _customerSpawnTimer;
        private float _customerSpawnInterval = 30f; // 每 30 秒生成一个顾客

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
        }

        private void Update()
        {
            UpdateCustomerSpawning();
        }

        private void UpdateCustomerSpawning()
        {
            _customerSpawnTimer += Time.deltaTime;

            if (_customerSpawnTimer >= _customerSpawnInterval)
            {
                _customerSpawnTimer = 0f;
                SpawnCustomer();
            }
        }

        public void AddToInventory(string itemId, int amount)
        {
            if (inventory.ContainsKey(itemId))
            {
                inventory[itemId] += amount;
            }
            else
            {
                inventory[itemId] = amount;
            }

            EventBus.Publish(new ItemAddedEvent { ItemId = itemId, Amount = amount });
        }

        public void RemoveFromInventory(string itemId, int amount)
        {
            if (inventory.ContainsKey(itemId) && inventory[itemId] >= amount)
            {
                inventory[itemId] -= amount;

                if (inventory[itemId] <= 0)
                {
                    inventory.Remove(itemId);
                }

                EventBus.Publish(new ItemRemovedEvent { ItemId = itemId, Amount = amount });
            }
        }

        public void SetPrice(string itemId, int price)
        {
            prices[itemId] = price;
        }

        public int GetPrice(string itemId)
        {
            if (prices.ContainsKey(itemId))
            {
                return prices[itemId];
            }

            return 10; // 默认价格
        }

        private void SpawnCustomer()
        {
            Debug.Log("新顾客进入商店");
        }

        public void SellItem(string itemId, int amount, int price)
        {
            RemoveFromInventory(itemId, amount);

            int totalGold = amount * price;
            Debug.Log($"售出 {itemId} x{amount}, 获得 {totalGold}G");
        }
    }
}
