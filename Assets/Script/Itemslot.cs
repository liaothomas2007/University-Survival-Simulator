using UnityEngine;
using TMPro;
using UnityEngine.UI; // ⚠️ 關鍵新增：必須引入這個才能控制 UI Image 元件！

public class ItemSlot : MonoBehaviour
{
    [Header("格子狀態")]
    public string myItemName; 

    [Header("UI 顯示設定")]
    public TextMeshProUGUI slotText; 
    public Image slotIcon; // 👈 全新新增：用來顯示道具圖片的框框！

    /// <summary>
    /// 改良版：生成格子時，除了道具名，連圖片一併傳進來
    /// </summary>
    public void SetupSlot(string itemName, Sprite itemSprite)
    {
        myItemName = itemName;

        if (slotText != null)
        {
            slotText.text = itemName; 
        }

        // 💡 新增：如果資料庫有給圖片，就把它換上去！
        if (slotIcon != null && itemSprite != null)
        {
            slotIcon.sprite = itemSprite;
        }

        gameObject.name = itemName; 
    }

    public void UseItem()
    {
        PlayerManager.Instance.UseItem(myItemName);

        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateAllUI(); 
        }

        Destroy(gameObject);
    }
}