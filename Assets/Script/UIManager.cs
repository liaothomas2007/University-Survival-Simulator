using UnityEngine;
using TMPro; // 必須引入 TextMeshPro，不然會認不得 TextMeshProUGUI
using UnityEngine.UI; // 💡 必須引入這個，編譯器才認識 Slider
public class UIManager : MonoBehaviour
{
    // 單例模式，讓其他腳本可以隨時呼叫它更新畫面
    public static UIManager Instance { get; private set; }

    [Header("狀態數值 UI")]
    public TextMeshProUGUI staminaText;   // 精力文字
    public TextMeshProUGUI stressText;    // 壓力文字
    public TextMeshProUGUI progressText;  // 進度文字
    public TextMeshProUGUI moneyText; // 金錢文字
    public Slider progressSlider;

    [Header("基礎屬性 UI")]
    public TextMeshProUGUI strengthText;     // 力量
    public TextMeshProUGUI charismaText;     // 魅力
    public TextMeshProUGUI fitnessText;      // 體質
    public TextMeshProUGUI willpowerText;    // 意志
    public TextMeshProUGUI intelligenceText; // 智力
    public TextMeshProUGUI luckText;  // 幸運

    [Header("屬性加值 (Modifiers)")]
    public TextMeshProUGUI strengthModText;
    public TextMeshProUGUI intelligenceModText;
    public TextMeshProUGUI fitnessModText;
    public TextMeshProUGUI charismaModText;
    public TextMeshProUGUI willpowerModText;
    public TextMeshProUGUI luckModText;

    [Header("時間與地點顯示")]
    public TextMeshProUGUI timeText;     // 顯示：第 X 天 - 早上
    public TextMeshProUGUI locationText; // ✨ 新增：顯示當前地點（例如：📍 目前位置：學生宿舍）

    [Header("本場景專屬設定")]
    // ✨ 開放這個洞，讓 UI 同學在每個場景填寫不同的名字
    public string sceneLocationName = "未命名地點";

    [Header("特效預製體")]
    public GameObject floatingTextPrefab;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this.gameObject);
        else Instance = this;
    }

    private void Start()
    {
        // 遊戲一開始，先抓取初始數值並顯示在畫面上
        UpdateAllUI();
    }

    // ==========================================
    // 【核心功能】抓取 PlayerManager 的數字，變成畫面上的字
    // ==========================================
    public void UpdateAllUI()
    {
        if (PlayerManager.Instance == null) return;

        // 1. 更新精力、壓力、進度、金錢
        SetText(staminaText, $"精力:{PlayerManager.Instance.currentStamina} / {PlayerManager.Instance.maxStamina}");
        SetText(stressText, $"壓力:{PlayerManager.Instance.stress}%");
        SetText(moneyText, $"金錢:${PlayerManager.Instance.money}");
        if (progressSlider != null)
        {
            progressSlider.value = PlayerManager.Instance.studyProgress;
        }
        if (progressText != null)
        {   
            // 讓文字只顯示單純的百分比（例如：55%），之後可以疊在進度條正中央
            progressText.text = $"{PlayerManager.Instance.studyProgress}%";
        }
        
        // 2. 更新時間
        if (TimeManager.Instance != null && timeText != null)
        {
            timeText.text = $"時間:第{TimeManager.Instance.currentDay}天";
        }

        // 更新地點顯示
        if (locationText != null)
        {
           locationText.text = $"地點:{sceneLocationName}";
        }

        // 3. 更新五維屬性與幸運 (帶入雙文字框)
        UpdateStatDisplay(strengthText, strengthModText, "力量", PlayerManager.Instance.strength);
        UpdateStatDisplay(intelligenceText, intelligenceModText, "智商", PlayerManager.Instance.intelligence);
        UpdateStatDisplay(fitnessText, fitnessModText, "體質", PlayerManager.Instance.fitness);
        UpdateStatDisplay(charismaText, charismaModText, "魅力", PlayerManager.Instance.charisma);
        UpdateStatDisplay(willpowerText, willpowerModText, "意志", PlayerManager.Instance.willpower);
        UpdateStatDisplay(luckText, luckModText, "幸運", PlayerManager.Instance.luck);
    }

    // 輔助函式：把基礎數值和加值拆開顯示
    private void UpdateStatDisplay(TextMeshProUGUI baseText, TextMeshProUGUI modText, string statName, int value)
    {
        // 顯示左邊的基礎名字跟數值 (例如： "力量：10")
        if (baseText != null) 
        {
            baseText.text = $"{statName}:{value}";
        }
        
        // 顯示右邊的加值 (例如： "+0" 或 "-1")
        if (modText != null)
        {
            int modifier = PlayerManager.Instance.GetStatModifier(value);
            string sign = modifier >= 0 ? "+" : "";
            modText.text = $"{sign}{modifier}"; // 如果想要括號，可以改成 $"({sign}{modifier})"
        }
    }

    // 安全設定文字，防止 None 報錯
    private void SetText(TextMeshProUGUI uiText, string content)
    {
        if (uiText != null) uiText.text = content;
    }

    // ==========================================
    // 召喚浮動文字特效
    // ==========================================
    // ==========================================
    // 召喚浮動文字特效 (改良版：防止被 Layout Group 綁架)
    // ==========================================
    public void ShowFloatingText(TextMeshProUGUI targetUI, string message, Color color)
    {
        if (floatingTextPrefab == null || targetUI == null) return;

        // 💡 關鍵修改：往上尋找最外層的 Canvas
        Canvas canvas = targetUI.GetComponentInParent<Canvas>();
        
        // 如果有找到 Canvas，就把它當作特效的父物件；沒找到才用原本的
        Transform spawnParent = canvas != null ? canvas.transform : targetUI.transform.parent;

        // 生成特效 (座標對齊目標 UI，但父物件改為 Canvas)
        GameObject floatingObj = Instantiate(floatingTextPrefab, targetUI.transform.position, Quaternion.identity, spawnParent);
        
        FloatingText ft = floatingObj.GetComponent<FloatingText>();
        if (ft != null)
        {
            ft.StartFloating(message, color);
        }
    }


}