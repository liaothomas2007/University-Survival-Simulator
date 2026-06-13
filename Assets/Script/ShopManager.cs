using UnityEngine;
using UnityEngine.SceneManagement;

public class ShopManager : MonoBehaviour
{
    /// <summary>
    /// 通用的購買道具邏輯
    /// </summary>
    public void BuyItem(string itemName, int price)
    {
        if (PlayerManager.Instance.money >= price)
        {
            PlayerManager.Instance.ModifyMoney(-price);
            PlayerManager.Instance.backpack.Add(itemName);
            
            Debug.Log($"[商店] 購買成功：{itemName}！目前背包有 {PlayerManager.Instance.backpack.Count} 個物品");
        }
        else
        {
            Debug.Log($"[商店] 餘額不足！無法購買 {itemName}。");
        }
    }

    // ==========================================
    // 【UI 按鈕綁定區：屬性提升道具】
    // ==========================================
    
    public void ClickBuyProtein()
    {
        // 高蛋白粉：喝了會變壯 (預計加力量、體質)
        BuyItem("巨石強森高蛋白粉", 120);
    }

    public void ClickBuyAllPassCandy()
    {
        // 歐趴糖：學長姐的加持 (預計加智力)
        BuyItem("直屬學長的歐趴糖", 50);
    }

    public void ClickBuyPerfume()
    {
        // 香水：聯誼必備 (預計加魅力)
        BuyItem("斬男/斬女費洛蒙香水", 200);
    }

    public void ClickBuyChickenSoup()
    {
        // 心靈雞湯：熬夜不崩潰 (預計加意志)
        BuyItem("深夜勵志心靈雞湯", 80);
    }

    public void ClickBuyLuckyCharm()
    {
        // 御守：期末考猜題全中 (預計加幸運)
        BuyItem("大甲鎮瀾宮考試御守", 150);
    }
    // <summary>
    /// 給「離開商店」按鈕綁定的功能
    /// </summary>
    public void LeaveShop()
    {
        SceneManager.LoadScene("test_ui"); 
    }
}
