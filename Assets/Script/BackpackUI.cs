using UnityEngine;
using System.Collections.Generic; // 引入 List 集合工具

public class BackpackUI : MonoBehaviour
{
    // 💡 建立一個小結構，用來在 Inspector 裡配對「名字」與「圖片」
    [System.Serializable]
    public struct ItemImageMapping
    {
        public string itemName;   // 道具名稱 (必須跟商店買的一模一樣)
        public Sprite itemIcon;   // 道具的圖片 Sprite
    }

    [Header("UI 關聯設定")]
    public GameObject slotPrefab;      
    public Transform contentTarget;    

    [Header("🎒 道具圖片資料庫 (在這裡設定對照表)")]
    // 👈 這個清單會變成 Unity 介面裡的精美對照表
    public List<ItemImageMapping> itemDatabase = new List<ItemImageMapping>();

    private void OnEnable()
    {
        RefreshBackpack();
    }

    public void RefreshBackpack()
    {
        foreach (Transform child in contentTarget)
        {
            Destroy(child.gameObject);
        }

        foreach (string item in PlayerManager.Instance.backpack)
        {
            GameObject newSlot = Instantiate(slotPrefab, contentTarget);
            
            // 💡 核心魔法：去對照表抓出這個道具對應的圖片
            Sprite correctSprite = FindSpriteByName(item);

            // 把名字和抓到的圖片一起丟給格子顯示
            newSlot.GetComponent<ItemSlot>().SetupSlot(item, correctSprite);
        }
    }

    /// <summary>
    /// 輔助功能：用道具名字去資料庫搜尋圖片
    /// </summary>
    private Sprite FindSpriteByName(string name)
    {
        foreach (var mapping in itemDatabase)
        {
            if (mapping.itemName == name)
            {
                return mapping.itemIcon; // 找到了，回傳圖片！
            }
        }
        Debug.LogWarning($"[背包系統] 找不到道具 '{name}' 的對應圖片，請檢查資料庫設定！");
        return null; // 找不到就回傳空值
    }
}