using UnityEngine;
using UnityEngine.SceneManagement;

public enum EndingType 
{ 
    None, 
    StressDropOut,   // 壓力爆表退學
    Final_Bad,       // 期末死當
    Final_Normal,    // 普通結局
    Final_Perfect    // 完美結局
}

public class PlayerManager : MonoBehaviour
{
    // ==========================================
    // 【單例模式】讓其他腳本可以輕鬆呼叫這個腳本
    // ==========================================
    
    public static PlayerManager Instance { get; private set; }

    [Header("結局狀態")]
    public EndingType currentEnding = EndingType.None;
    
    [Header("基礎六維")]
    public int strength = 10;     // 力量
    public int intelligence = 10; // 智力
    public int fitness = 10;      // 體質
    public int charisma = 10;     // 魅力
    public int willpower = 10;    // 意志
    public int luck = 10;         // 幸運

    [Header("狀態數值")]
    public int maxStamina = 3;    // 每天最大精力 (早、中、晚)
    public int currentStamina;    // 當前精力
    public int studyProgress = 0; // 讀書進度 (0~100)
    public int stress = 0;        // 壓力值 (0~100)
    public int money = 500;       // 初始金錢

    [Header("背包系統")]
    // 用來儲存玩家目前擁有的所有道具名稱
    public System.Collections.Generic.List<string> backpack = new System.Collections.Generic.List<string>();

    // 在遊戲剛啟動時執行
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // ✨ 核心魔法：讓這個大腦跨場景長生不老！
        }
        else
        {
            // 💀 關鍵防禦：如果去到新場景，新場景自己也帶了一個 PlayerManager，
            // 必須立刻把這個「剛出生的複製人」掐死，否則他會篡位並把數值洗成初始值！
            Destroy(gameObject);
        }
    }

    [Header("社交與社團擴充系統")]
    public string currentClub = "無";   // 目前加入的社團名稱
    public string clubType = "無";      // 社團類型 (Academic, Performance, Sports)
    public int trueLoveCount = 0;       // 當前的真愛/邂逅數量

    [Header("圖書館借閱系統")]
    public bool hasBorrowedBook = false; // 身上有沒有借來的書
    public int bookDueDate = -1;         // 還書期限（紀錄是第幾天）
    public bool hasMysteriousBook = false;   // 是否持有神祕未知古籍
    private void Start()
    {
        // 遊戲開始時，將當前精力補滿
        currentStamina = maxStamina;
    }

    // ==========================================
    // 【數值修改函式】提供給其他組員呼叫的工具
    // ==========================================

    /// <summary>
    /// 修改壓力值 (會自動限制在 0 ~ 100 之間)
    /// </summary>
    /// <param name="amount">填入正數增加壓力，負數減少壓力</param>
    public void ModifyStress(int amount)
    {
        stress += amount;
        stress = Mathf.Clamp(stress, 0, 100); 

        // 壓力達到 100 直接送去結算畫面！
        if (stress >= 100)
        {
            Debug.Log("💀 壓力達到 100%，心態徹底崩潰，選擇休學！");
            currentEnding = EndingType.StressDropOut;
            SceneManager.LoadScene("GameOverScene");
        }
    }

    /// <summary>
    /// 增加讀書進度
    /// </summary>
    public void AddStudyProgress(int amount)
    {
        studyProgress += amount;
        studyProgress = Mathf.Clamp(studyProgress, 0, 100);
        Debug.Log("讀書進度提升！目前進度：" + studyProgress + "%");
    }

    /// <summary>
    /// 消耗精力 (回傳 true 代表消耗成功，false 代表精力不足)
    /// </summary>
    public bool ConsumeStamina(int amount = 1)
    {
        if (currentStamina >= amount)
        {
            currentStamina -= amount;
            Debug.Log("消耗了 " + amount + " 點精力。剩餘精力：" + currentStamina);
            return true;
        }
        else
        {
            Debug.LogWarning("精力不足！無法執行行動。");
            return false;
        }
    }
    /// <summary>
    /// 回復特定數量的精力 (自動限制不超過最大精力)
    /// </summary>
    public void RestoreStamina(int amount)
    {
        currentStamina += amount;
        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
        Debug.Log("回復了 " + amount + " 點精力。當前精力：" + currentStamina);
    }   

    /// <summary>
    /// 換日功能：重置精力
    /// </summary>
    public void ResetStaminaForNewDay()
    {
        currentStamina = maxStamina;
        Debug.Log("新的一天開始了！精力已回滿。");
    }

    /// <summary>
    /// 調整力量數值
    /// </summary>
    public void ModifyStrength(int amount)
    {
        strength += amount;
        strength = Mathf.Clamp(strength, 0, 999);
        Debug.Log("力量數值調整，當前力量：" + strength + "%");
    }

    /// <summary>
    /// 調整智力數值
    /// </summary>
    public void ModifyIntelligence(int amount)
    {
        intelligence += amount;
        intelligence = Mathf.Clamp(intelligence, 0, 999);
        Debug.Log("智力數值調整，當前智力：" + intelligence + "%");
    }

    /// <summary>
    /// 調整體質數值
    /// </summary>
    public void ModifyFitness(int amount)
    {
        fitness += amount;
        fitness = Mathf.Clamp(fitness, 0, 999);
        Debug.Log("體質數值調整，當前體質：" + fitness + "%");
    }

    /// <summary>
    /// 調整魅力數值
    /// </summary>
    public void ModifyCharisma(int amount)
    {
        charisma += amount;
        charisma = Mathf.Clamp(charisma, 0, 999);
        Debug.Log("魅力數值調整，當前魅力：" + charisma + "%");
    }

    /// <summary>
    /// 調整意志數值
    /// </summary>
    public void ModifyWillpower(int amount)
    {
        willpower += amount;
        willpower = Mathf.Clamp(willpower, 0, 999);
        Debug.Log("意志數值調整，當前意志：" + willpower + "%");
    }

    /// <summary>
    /// 修改金錢 (正數加錢，負數扣錢)
    /// </summary>
    public void ModifyMoney(int amount)
    {
        money += amount;
        if (money < 0) money = 0; // 防止變成負債
        Debug.Log($"金錢變化：{amount}，剩餘金錢：{money}");
    }

    /// <summary>
    /// 修改幸運值
    /// </summary>
    public void ModifyLuck(int amount)
    {
        luck += amount;
        luck = Mathf.Clamp(luck, 0, 999);
        Debug.Log($"幸運值變化，目前幸運：{luck}");
    }
    
    // ==========================================
    // 【屬性轉換工具】將基礎數值轉換為 D&D 加值
    // ==========================================
    
    /// <summary>
    /// 輸入屬性數值，回傳對應的擲骰加成 (10為基準0，每2點一階)
    /// </summary>
    public int GetStatModifier(int statValue)
    {
        // 關鍵：除以 2f (轉為浮點數)，再用 FloorToInt 向下取整
        // 這樣 9 -> (9-10)/2f = -0.5 -> 向下取整變成 -1
        return Mathf.FloorToInt((statValue - 10) / 2f);
    }
   // ==========================================
    // 【全新新增：使用背包道具功能】
    // ==========================================

    /// <summary>
    /// 使用背包中的道具，並根據道具名稱提升對應的六維數值
    /// </summary>
    /// <param name="itemName">要使用的道具名稱</param>
    public void UseItem(string itemName)
    {
        // 1. 先檢查背包裡到底有沒有這個道具，沒有就拒絕執行
        if (!backpack.Contains(itemName))
        {
            Debug.LogWarning($"[背包系統] 錯誤！背包裡根本沒有：{itemName}");
            return;
        }

        // 2. 核心邏輯：判斷道具名稱，拿對應的工具來加數值
        switch (itemName)
        {
            case "巨石強森高蛋白粉":
                ModifyStrength(2); // 呼叫你寫好的力量修改
                ModifyFitness(1);  // 呼叫你寫好的體質修改
                Debug.Log("🎒 [使用道具] 喝下高蛋白，力量+2，體質+1！");
                break;

            case "直屬學長的歐趴糖":
                ModifyIntelligence(2);
                Debug.Log("🎒 [使用道具] 吃下歐趴糖，智力+2！");
                break;

            case "斬男/斬女費洛蒙香水":
                ModifyCharisma(3);
                Debug.Log("🎒 [使用道具] 噴上香水，魅力+3！");
                break;

            case "深夜勵志心靈雞湯":
                ModifyWillpower(2);
                ModifyStress(-10); // 減少壓力
                Debug.Log("🎒 [使用道具] 喝下雞湯，意志+2，壓力減少10！");
                break;

            case "大甲鎮瀾宮考試御守":
                ModifyLuck(5);
                Debug.Log("🎒 [使用道具] 裝備御守，幸運+5！");
                break;

            default:
                Debug.LogWarning($"🎒 [使用道具] 找不到 {itemName} 的對應效果，請確認名稱是否打錯！");
                return; // 如果名字不對，就不消耗道具，直接結束
        }

        // 3. 數值加完後，將這個道具從大腦的背包清單中「消耗（移除）」掉
        backpack.Remove(itemName);
        Debug.Log($"🎒 [使用道具] 消耗了 {itemName}，背包剩餘數量：{backpack.Count}");
    }
}