using UnityEngine;

public class DiceManager : MonoBehaviour
{
    // 單例模式：讓其他腳本可以直接呼叫 DiceManager.Instance
    public static DiceManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }

    /// <summary>
    /// 進行 D20 判定 (Skill Check)
    /// </summary>
    /// <param name="statBonus">玩家的屬性數值 (例如智力、魅力)</param>
    /// <param name="dc">難度門檻 (Difficulty Class)</param>
    /// <returns>回傳 true 代表成功，false 代表失敗</returns>
    public bool RollCheck(int statBonus, int dc)
    {
        // Unity 語法陷阱：整數的 Random.Range(min, max)，max 是「不包含」的！
        // 所以要產生 1~20，必須寫成 (1, 21)
        int roll = Random.Range(1, 21);
        int total = roll + statBonus;

        Debug.Log($"🎲 擲骰！骰面: {roll} + 屬性加值: {statBonus} = 總和: {total} (難度門檻: {dc})");

        // 規則 1：大成功 (Critical Success) - 骰面擲出 20，無視難度直接成功
        if (roll == 20)
        {
            Debug.Log("✨ 大成功 (Critical Success)！奇蹟發生了！");
            return true;
        }

        // 規則 2：大失敗 (Critical Failure) - 骰面擲出 1，無視加成直接失敗
        if (roll == 1)
        {
            Debug.Log("💀 大失敗 (Critical Failure)！運氣背到家...");
            return false;
        }

        // 規則 3：一般判定 - 總和 >= 難度門檻
        if (total >= dc)
        {
            Debug.Log("✅ 判定成功！");
            return true;
        }
        else
        {
            Debug.Log("❌ 判定失敗！");
            return false;
        }
    }

    // 💡 定義四種擲骰結果
    public enum RollResult
    {
        CriticalFailure, // 大失敗 (骰面 1)
        Failure,         // 一般失敗
        Success,         // 一般成功
        CriticalSuccess  // 大成功 (骰面 20)
    }

    /// <summary>
    /// 進階版 D20 判定，回傳詳細的成功與失敗狀態
    /// </summary>
    public RollResult RollCheckDetailed(int statBonus, int dc)
    {
        int roll = Random.Range(1, 21);
        int total = roll + statBonus;

        Debug.Log($"🎲 擲骰判定！骰面: {roll} + 加值: {statBonus} = 總和: {total} (門檻: {dc})");

        if (roll == 20) return RollResult.CriticalSuccess;
        if (roll == 1) return RollResult.CriticalFailure;
        if (total >= dc) return RollResult.Success;
        
        return RollResult.Failure;
    }
}