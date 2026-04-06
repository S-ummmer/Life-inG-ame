using UnityEngine;

namespace DreamFarm.Systems.Shop
{
    /// <summary>
    /// 顾客 AI - 自动浏览货架并购买
    /// </summary>
    public class Customer : MonoBehaviour
    {
        [Header("顾客类型")]
        public CustomerType type = CustomerType.Normal;

        [Header("状态")]
        public int goldToSpend = 50;
        public bool isShopping = true;

        public enum CustomerType
        {
            Normal,      // 普通居民
            Foodie,      // 美食家 - 偏好高品质
            Tourist,     // 游客 - 偏好特产
            Wholesaler,  // 批发商 - 大量采购
            VIP          // VIP - 高消费
        }

        public void Initialize(CustomerType customerType)
        {
            type = customerType;

            switch (customerType)
            {
                case CustomerType.Normal:
                    goldToSpend = Random.Range(20, 50);
                    break;
                case CustomerType.Foodie:
                    goldToSpend = Random.Range(50, 100);
                    break;
                case CustomerType.Tourist:
                    goldToSpend = Random.Range(30, 60);
                    break;
                case CustomerType.Wholesaler:
                    goldToSpend = Random.Range(100, 200);
                    break;
                case CustomerType.VIP:
                    goldToSpend = Random.Range(200, 500);
                    break;
            }
        }

        public void BrowseAndBuy()
        {
            isShopping = true;
        }

        public void Leave()
        {
            isShopping = false;
            Destroy(gameObject);
        }
    }
}
