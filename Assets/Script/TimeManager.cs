using UnityEngine;
using UnityEngine.SceneManagement;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance;

    [Header("時間變數設定")]
    public int currentDay = 1;
    public int maxDays = 30;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void NextDay()
    {
        currentDay++;
        Debug.Log($"===== 睡覺換日！現在是 第 {currentDay} 天 =====");
        
        if (PlayerManager.Instance != null)
        {
            PlayerManager.Instance.ResetStaminaForNewDay();
        }
        
        // ==========================================
        // 📅 第 15 天：期中測驗 (失敗扣進度)
        // ==========================================
        if (currentDay == 15)
        {
            if (ExamMiniGameUI.Instance != null && DiceRollUI.Instance != null)
            {
                // 1. 啟動記憶小遊戲
                ExamMiniGameUI.Instance.StartMiniGame((miniGameBonus) => 
                {
                    // 2. 結算小遊戲給的加成
                    int baseBonus = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.intelligence);
                    int finalBonus = baseBonus + miniGameBonus;
                    string buffHint = miniGameBonus >= 0 ? $"<color=green>(記憶成功: 加值 +{miniGameBonus})</color>" 
                                                         : $"<color=red>(腦袋空白: 減值 {miniGameBonus})</color>";

                    // 3. 啟動擲骰子
                    DiceRollUI.Instance.StartRoll($"【期中測驗】\n{buffHint}", finalBonus, 10, (result) => 
                    {
                        if (result == DiceManager.RollResult.Failure || result == DiceManager.RollResult.CriticalFailure)
                        {
                            Debug.Log("💥 期中考搞砸了，進度大倒退！");
                            PlayerManager.Instance.AddStudyProgress(-30); 
                        }
                        
                        if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
                    });
                });
            }
        }
      
        // ==========================================
        // 📅 第 31 天：期末最終大考 (決定結局)
        // ==========================================
        else if (currentDay > maxDays)
        {
            Debug.Log("⚠️ 進入第 31 天！準備觸發結局審判！");

            // 檢查 UI 是否都健在
            if (ExamMiniGameUI.Instance != null && DiceRollUI.Instance != null)
            {
                ExamMiniGameUI.Instance.StartMiniGame((miniGameBonus) => 
                {
                    int baseBonus = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.intelligence);
                    int finalBonus = baseBonus + miniGameBonus;
                    string buffHint = miniGameBonus >= 0 ? $"<color=green>(記憶成功: 加值 +{miniGameBonus})</color>" 
                                                         : $"<color=red>(腦袋空白: 減值 {miniGameBonus})</color>";

                    DiceRollUI.Instance.StartRoll($"【期末最終大考】\n{buffHint}", finalBonus, 15, (result) => 
                    {
                        bool isPassed = (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess);
                        bool isProgressFull = PlayerManager.Instance.studyProgress >= 100;

                        if (!isPassed && !isProgressFull) 
                            PlayerManager.Instance.currentEnding = EndingType.Final_Bad;
                        else if (isPassed && isProgressFull) 
                            PlayerManager.Instance.currentEnding = EndingType.Final_Perfect;
                        else 
                            PlayerManager.Instance.currentEnding = EndingType.Final_Normal;

                        SceneManager.LoadScene("GameOverScene");
                    });
                });
            }
            else
            {
                // ✨ 防呆機制：如果忘記放面板，印出紅字警告，並「強制」給一個普通結局跳轉！
                Debug.LogError("🚨 嚴重錯誤：找不到小遊戲或骰子面板！強制中斷並跳轉結算畫面！請檢查當前場景的 GameManager！");
                
                if (PlayerManager.Instance != null)
                {
                    PlayerManager.Instance.currentEnding = EndingType.Final_Normal;
                }
                SceneManager.LoadScene("GameOverScene");
            }
        }
    }
}