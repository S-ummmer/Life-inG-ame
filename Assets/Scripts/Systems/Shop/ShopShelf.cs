using UnityEngine;

namespace DreamFarm.Systems.Shop
{
    /// <summary>
    /// 商店货架组件
    /// </summary>
    public class ShopShelf : MonoBehaviour
    {
        [Header("设置")]
        public int capacity = 10;

        [Header("状态")]
        public string itemId;
        public int currentAmount;
        public bool isEmpty = true;

        public bool IsFull => currentAmount >= capacity;

        public void StockItem(string newItemId, int amount)
        {
            if (isEmpty || itemId == newItemId)
            {
                itemId = newItemId;
                currentAmount = Mathf.Min(currentAmount + amount, capacity);
                isEmpty = false;
            }
        }

        public void RemoveItem(int amount)
        {
            currentAmount -= amount;

            if (currentAmount <= 0)
            {
                isEmpty = true;
                itemId = null;
                currentAmount = 0;
            }
        }
    }
}
