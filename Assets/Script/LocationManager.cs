using UnityEngine;
using System; 
using Random = UnityEngine.Random; 

public class LocationManager : MonoBehaviour
{
    private const int HIGH_STAT_THRESHOLD = 20;
    private int lastEatenDay = -1;

    // ==========================================
    // 🏠 地點：宿舍 (Dormitory)
    // ==========================================

    [ContextMenu("測試：宿舍讀書")]
    public void Action_DormStudy()
    {
        Debug.Log("--- 玩家選擇：【宿舍】書桌前苦讀 ---");

        if (!PlayerManager.Instance.ConsumeStamina(1))
        {
            Debug.LogWarning("太累了，字都黏在一起了...請先休息換日！");
            return;
        }

        int buffProgress = 0;
        if (PlayerManager.Instance.hasBorrowedBook)
        {
            buffProgress = 10; 
            Debug.Log("💡 書包裡的參考書發揮作用了！今天的讀書效率大幅提升！");
        }

        int intBonus = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.intelligence);
        
        // ✨ 新版呼叫：等待動畫播完再結算
        if (DiceRollUI.Instance != null)
        {
            DiceRollUI.Instance.StartRoll("挑燈夜戰", intBonus, 12, (result) => 
            {
                if (result == DiceManager.RollResult.CriticalSuccess)
                {
                    int finalProgress = 15 + buffProgress;
                    PlayerManager.Instance.ModifyIntelligence(3); 
                    PlayerManager.Instance.AddStudyProgress(finalProgress);
                    
                    Debug.Log($"✨ 大成功！在室友打瓦的干擾下大喊let's go的時候依然突破自我，智力 +3，進度大躍進 (+{finalProgress})！");
                    if (UIManager.Instance != null)
                    {
                        UIManager.Instance.ShowFloatingText(UIManager.Instance.intelligenceText, "+3", Color.green);
                        UIManager.Instance.ShowFloatingText(UIManager.Instance.progressText, $"+{finalProgress}%", Color.green);
                    }
                }
                else if (result == DiceManager.RollResult.Success)
                {
                    int finalProgress = 10 + buffProgress;
                    PlayerManager.Instance.ModifyIntelligence(1);
                    PlayerManager.Instance.AddStudyProgress(finalProgress); 
                    PlayerManager.Instance.ModifyStress(5); 
                    
                    Debug.Log($"✅ 成功！讀懂了艱澀的理論，智力 +1，進度增加 (+{finalProgress})。");
                    if (UIManager.Instance != null)
                    {
                        UIManager.Instance.ShowFloatingText(UIManager.Instance.intelligenceText, "+1", Color.green);
                        UIManager.Instance.ShowFloatingText(UIManager.Instance.progressText, $"+{finalProgress}%", Color.green);
                        UIManager.Instance.ShowFloatingText(UIManager.Instance.stressText, "+5%", Color.red);
                    }
                }
                else if (result == DiceManager.RollResult.Failure)
                {
                    PlayerManager.Instance.ModifyStress(10);
                    Debug.Log("❌ 失敗！書本催眠術發動，沒吸收到什麼知識，壓力增加。");
                    if (UIManager.Instance != null) UIManager.Instance.ShowFloatingText(UIManager.Instance.stressText, "+10%", Color.red);
                }
                else if (result == DiceManager.RollResult.CriticalFailure)
                {
                    PlayerManager.Instance.ModifyStress(20);
                    Debug.Log("💀 大失敗！讀到一半把水打翻在筆記上，進度掛零，心態炸裂！");
                    if (UIManager.Instance != null) UIManager.Instance.ShowFloatingText(UIManager.Instance.stressText, "+20%", Color.red);
                }

                if (CampusEventManager.Instance != null) CampusEventManager.Instance.TriggerActionRelatedEvent(ActionType.Study);
                if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
            });
        }
    }

    [ContextMenu("測試：宿舍休息")]
    public void Action_DormRest()
    {
        Debug.Log("--- 玩家選擇：【宿舍】放鬆休息 ---");

        if (!PlayerManager.Instance.ConsumeStamina(1))
        {
            Debug.LogWarning("已經很晚了，請直接睡覺到達新的一天!");
            return;
        }

        PlayerManager.Instance.ModifyStress(-25);
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowFloatingText(UIManager.Instance.stressText, "-25%", Color.green);
        }
        Debug.Log("🛏️ 拿出快煮鍋煮了一碗熱騰騰的泡麵，吃飽躺平，身心舒暢！(壓力-25)");

        if (CampusEventManager.Instance != null) CampusEventManager.Instance.TriggerActionRelatedEvent(ActionType.Rest);
        if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
    }

    [ContextMenu("測試：宿舍睡覺")]
    public void Action_DormSleep()
    {
        Debug.Log("--- 玩家選擇：【宿舍】上床睡覺，結束這一天 ---");

        if (PlayerManager.Instance != null) PlayerManager.Instance.ModifyStress(-40);
        if (CampusEventManager.Instance != null) CampusEventManager.Instance.TriggerActionRelatedEvent(ActionType.Sleep);
        if (TimeManager.Instance != null) TimeManager.Instance.NextDay(); 

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowFloatingText(UIManager.Instance.stressText, "-40%", Color.green);
            UIManager.Instance.UpdateAllUI();
        }
        Debug.Log("💤 晚安！好好睡了一覺，精力已滿血復活！");
    }

    // ==========================================
    // 📚 地點：圖書館 (Library)
    // ==========================================
    
    [ContextMenu("測試：圖書館溫習")]
    public void Action_LibraryReview()
    {
        if (!PlayerManager.Instance.ConsumeStamina(1)) return;

        Debug.Log("📖 【圖書館】：你找了個安靜的位置開始啃課本。");
        int reviewProgress = 18; 

        PlayerManager.Instance.ModifyIntelligence(1); 
        PlayerManager.Instance.AddStudyProgress(reviewProgress);
        PlayerManager.Instance.ModifyStress(8);

        if (CampusEventManager.Instance != null) CampusEventManager.Instance.TriggerLibraryReviewEvent(reviewProgress);
        if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
    }

    [ContextMenu("測試：圖書館閱讀")]
    public void Action_LibraryRead()
    {
        if (!PlayerManager.Instance.ConsumeStamina(1)) return;

        Debug.Log("📚 【圖書館】：你挑了一本社會學與談吐相關的課外書，好像叫甚麼底層邏輯的。");
        int readProgress = 2; 

        PlayerManager.Instance.ModifyCharisma(2); 
        PlayerManager.Instance.AddStudyProgress(readProgress);
        PlayerManager.Instance.ModifyStress(-2);  

        if (CampusEventManager.Instance != null) CampusEventManager.Instance.TriggerLibraryReadEvent(readProgress);
        if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
    }

    [ContextMenu("測試：圖書館借書")]
    public void Action_LibraryBorrow()
    {
        if (PlayerManager.Instance.hasBorrowedBook)
        {
            Debug.LogWarning("⚠️ 你身上已經借了一本書了，還書之前不能再借新的！");
            return;
        }

        if (!PlayerManager.Instance.ConsumeStamina(1)) return;

        Debug.Log("🔖 【圖書館】：你向櫃檯登記借書。");
        PlayerManager.Instance.hasBorrowedBook = true;
        PlayerManager.Instance.bookDueDate = TimeManager.Instance.currentDay + 3;
        Debug.Log($"🕒 請在第 {PlayerManager.Instance.bookDueDate} 天結束前歸還，否則會有逾期罰款。");

        if (CampusEventManager.Instance != null) CampusEventManager.Instance.TriggerLibraryBorrowEvent();
        if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
    }

    [ContextMenu("測試：圖書館還書")]
    public void Action_LibraryReturn()
    {
        if (!PlayerManager.Instance.hasBorrowedBook)
        {
            Debug.LogWarning("⚠️ 你包包裡根本沒有借書，是要還什麼？");
            return;
        }

        if (!PlayerManager.Instance.ConsumeStamina(1)) return;

        Debug.Log("✅ 【圖書館】：你將借來的書完好地歸還給櫃檯。");
        PlayerManager.Instance.hasBorrowedBook = false;
        PlayerManager.Instance.bookDueDate = -1;
        PlayerManager.Instance.hasMysteriousBook = false; 

        if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
    }

    // ==========================================
    // 🏫 地點：教室 (Classroom)
    // ==========================================

    [ContextMenu("測試：教室專心聽課")]
    public void ExecuteClassFocus()
    {
        Debug.Log("👨‍🏫 [教室] 你選擇坐在前排認真聽課。");
        if (!PlayerManager.Instance.ConsumeStamina(1)) return; 

        PlayerManager.Instance.ModifyWillpower(2); 
        int willBonus = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.willpower);
        
        if (DiceRollUI.Instance != null)
        {
            DiceRollUI.Instance.StartRoll("專心聽課", willBonus, 12, (result) => 
            {
                if (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess) 
                {
                    Debug.Log("<color=lime>🎓 認真上課成功：智力+3，課業進度+7！</color>");
                    PlayerManager.Instance.ModifyIntelligence(3);
                    PlayerManager.Instance.AddStudyProgress(7);
                } 
                else 
                {
                    Debug.Log("<color=orange>🛌 認真上課失敗：有同學上課亂叫殺!!!!，你有點不知所措，意志微幅降低 2 點。</color>");
                    PlayerManager.Instance.ModifyWillpower(-2);
                }

                if (CampusEventManager.Instance != null)
                {
                    bool isQuizTriggered = CampusEventManager.Instance.TriggerSuddenQuiz();
                    if (isQuizTriggered) Debug.Log("📝 [敘事攔截] 本堂課被小考突襲！原定的課堂插曲暫不觸發。");
                    else CampusEventManager.Instance.CheckClassFocusEvents();
                }

                if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
            });
        }
    }

    [ContextMenu("測試：教室自習")]
    public void ExecuteClassOwnStudy()
    {
        Debug.Log("📖 [教室] 你攤開自己的書開始讀。");
        if (!PlayerManager.Instance.ConsumeStamina(1)) return;

        int intBonus = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.intelligence);
        if (DiceRollUI.Instance != null)
        {
            DiceRollUI.Instance.StartRoll("課堂自習", intBonus, 13, (result) => 
            {
                if (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess) 
                {
                    Debug.Log("<color=lime>⚡ 讀自己的書成功：進度大幅提升 20 點！壓力+5。</color>");
                    PlayerManager.Instance.AddStudyProgress(20);
                    PlayerManager.Instance.ModifyStress(5);
                } 
                else 
                {
                    Debug.Log("<color=cyan>📝 讀自己的書失敗：邊聽邊讀。進度微幅+8，智力微幅+1。</color>");
                    PlayerManager.Instance.AddStudyProgress(8);
                    PlayerManager.Instance.ModifyIntelligence(1);
                }

                if (CampusEventManager.Instance != null)
                {
                    bool isQuizTriggered = CampusEventManager.Instance.TriggerSuddenQuiz();
                    if (isQuizTriggered) Debug.Log("📝 [敘事攔截] 本堂課被小考突襲！原定的課堂插曲暫不觸發。");
                    else CampusEventManager.Instance.CheckClassOwnStudyEvents();
                }

                if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
            });
        }
    }

    [ContextMenu("測試：教室玩手機")]
    public void ExecuteClassPlayPhone()
    {
        Debug.Log("📱 [教室] 你把手機藏起來開始刷。");
        if (!PlayerManager.Instance.ConsumeStamina(1)) return;

        if (CampusEventManager.Instance != null) CampusEventManager.Instance.CheckClassPlayPhoneEvents();
        if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
    }

    // ==========================================
    // 🍱 地點：食堂 (Canteen)
    // ==========================================

    [ContextMenu("測試：食堂吃飯")]
    public void Action_CanteenEat()
    {
        Debug.Log("--- 玩家選擇：【食堂】享用美味午餐 ---");

        if (TimeManager.Instance != null && TimeManager.Instance.currentDay == lastEatenDay)
        {
            Debug.LogWarning("⚠️ 肚子還飽著呢！食堂一天只能吃一次，請明天再來。");
            return;
        }

        if (!PlayerManager.Instance.ConsumeStamina(1))
        {
            Debug.LogWarning("精力不足，沒力氣走到食堂了！請先休息。");
            return;
        }

        if (TimeManager.Instance != null) lastEatenDay = TimeManager.Instance.currentDay;

        PlayerManager.Instance.RestoreStamina(2);
        if (UIManager.Instance) UIManager.Instance.ShowFloatingText(UIManager.Instance.staminaText, "+2", Color.green);

        int randomStat = Random.Range(0, 2); 
        if (randomStat == 0)
        {
            PlayerManager.Instance.ModifyFitness(1); 
            if (UIManager.Instance) UIManager.Instance.ShowFloatingText(UIManager.Instance.fitnessText, "+1", Color.green);
        }
        else
        {
            PlayerManager.Instance.ModifyFitness(1);
            if (UIManager.Instance) UIManager.Instance.ShowFloatingText(UIManager.Instance.fitnessText, "+1", Color.green);
        }

        if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
        if (CampusEventManager.Instance != null && UnityEngine.Random.value < 0.30f)
        {
            CampusEventManager.Instance.TriggerCanteenEvent();
        }
    }

    [ContextMenu("測試：食堂打工")]
    public void Action_CanteenWork()
    {
        Debug.Log("--- 玩家選擇：【食堂】排班打工 ---");

        if (!PlayerManager.Instance.ConsumeStamina(1))
        {
            Debug.LogWarning("精力不足，沒辦法打工搬重物！");
            return;
        }

        if (DiceRollUI.Instance != null)
        {
            DiceRollUI.Instance.StartRoll("食堂打工", 0, 10, (result) => 
            {
                if (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess)
                {
                    int randomStat = Random.Range(1, 4);
                    switch (randomStat)
                    {
                        case 1: PlayerManager.Instance.ModifyFitness(1); break;
                        case 2: PlayerManager.Instance.ModifyIntelligence(1); break;
                        case 3: PlayerManager.Instance.ModifyCharisma(1); break;
                    }
                    Debug.Log("💪 打工順利結束，賺取了經驗！");
                }
                else
                {
                    Debug.Log("打工手忙腳亂，什麼也沒學到，還累壞了。");
                }

                if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
            });
        }
    }

    // ==========================================
    // 🏀 地點：體育館 (Stadium)
    // ==========================================

    [ContextMenu("測試：體育館打球")]
    public void Action_StadiumPlayBall()
    {
        Debug.Log("--- 玩家選擇：【體育館】熱血打球 ---");

        if (!PlayerManager.Instance.ConsumeStamina(1))
        {
            Debug.LogWarning("精力不足，連球都拿不穩了！");
            return;
        }

        PlayerManager.Instance.ModifyFitness(1);
        if (UIManager.Instance) UIManager.Instance.ShowFloatingText(UIManager.Instance.fitnessText, "+1", Color.green);

        int fitnessBonus = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.fitness);
        
        if (DiceRollUI.Instance != null)
        {
            DiceRollUI.Instance.StartRoll("熱血打球", fitnessBonus, 10, (result) => 
            {
                if (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess)
                {
                    GrantRandomStatBonus("運動表現優秀");
                }

                if (PlayerManager.Instance.fitness > HIGH_STAT_THRESHOLD)
                {
                    GrantRandomStatBonus("高體質紅利");
                }

                if (UIManager.Instance) UIManager.Instance.UpdateAllUI();
                if (CampusEventManager.Instance != null && UnityEngine.Random.value < 0.30f)
                {
                    CampusEventManager.Instance.TriggerStadiumEvent();
                }
            });
        }
    }

    [ContextMenu("測試：體育館健身")]
    public void Action_StadiumWorkout()
    {
        Debug.Log("--- 玩家選擇：【體育館】瘋狂健身 ---");

        if (!PlayerManager.Instance.ConsumeStamina(1))
        {
            Debug.LogWarning("精力不足，強行健身會拉傷肌肉！");
            return;
        }

        PlayerManager.Instance.ModifyFitness(1);
        if (UIManager.Instance) UIManager.Instance.ShowFloatingText(UIManager.Instance.fitnessText, "+1", Color.green);

        int fitnessBonus = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.fitness);
        
        if (DiceRollUI.Instance != null)
        {
            DiceRollUI.Instance.StartRoll("瘋狂健身", fitnessBonus, 10, (result) => 
            {
                if (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess)
                {
                    GrantRandomStatBonus("健身成效顯著");
                }

                if (PlayerManager.Instance.fitness > HIGH_STAT_THRESHOLD)
                {
                    GrantRandomStatBonus("高力量紅利");
                }

                if (UIManager.Instance) UIManager.Instance.UpdateAllUI();
                if (CampusEventManager.Instance != null && UnityEngine.Random.value < 0.30f)
                {
                    CampusEventManager.Instance.TriggerStadiumEvent();
                }
            });
        }
    }

    [ContextMenu("測試：體育館看別人運動")]
    public void Action_StadiumEyeCandy()
    {
        Debug.Log("--- 玩家選擇：【體育館】坐在看台欣賞帥哥美女 ---");

        if (!PlayerManager.Instance.ConsumeStamina(1))
        {
            Debug.LogWarning("眼睛快閉上了，根本看不清看台上是誰...");
            return;
        }

        PlayerManager.Instance.ModifyStress(-15);
        PlayerManager.Instance.ModifyCharisma(1); 

        if (UIManager.Instance) UIManager.Instance.UpdateAllUI();
    }

    private void GrantRandomStatBonus(string reason)
    {
        int randomStat = Random.Range(0, 5); 
        switch (randomStat)
        {
            case 0: PlayerManager.Instance.ModifyFitness(1); break;
            case 1: PlayerManager.Instance.ModifyFitness(1); break;
            case 2: PlayerManager.Instance.ModifyCharisma(1); break;
            case 3: PlayerManager.Instance.ModifyIntelligence(1); break;
            case 4: PlayerManager.Instance.ModifyWillpower(1); break;
        }
        Debug.Log($" {reason}，獲得隨機屬性加成！");
    }

    // ==========================================
    // ♣️ 地點：社團教室 (Clubroom)
    // ==========================================

    private const int CLASS_DC = 10;    
    private const int CHAT_DC = 8;      
    private const int PRACTICE_DC = 12;  

    [ContextMenu("測試：上社課")]
    public void Action_AttendClass()
    {
        Debug.Log("--- 玩家選擇：【社團教室】認真聆聽社課講解 ---");

        if (!PlayerManager.Instance.ConsumeStamina(1))
        {
            Debug.LogWarning("精力不足，沒辦法認真聽課！");
            return;
        }

        int intBonus = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.intelligence);
        
        if (DiceRollUI.Instance != null)
        {
            DiceRollUI.Instance.StartRoll("認真聽社課", intBonus, CLASS_DC, (result) => 
            {
                if (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess)
                {
                    Debug.Log("🎓 聽懂了！智力+3，課業進度+5");
                    PlayerManager.Instance.ModifyIntelligence(3);
                    PlayerManager.Instance.AddStudyProgress(5);

                    if (UIManager.Instance != null)
                    {
                        UIManager.Instance.ShowFloatingText(UIManager.Instance.intelligenceText, "+3", Color.green);
                        UIManager.Instance.ShowFloatingText(UIManager.Instance.progressText, "+5%", Color.green);
                    }
                }
                else
                {
                    Debug.Log("... 聽不太懂，還是稍微加了點經驗。智力+1");
                    PlayerManager.Instance.ModifyIntelligence(1);
                    if (UIManager.Instance != null) UIManager.Instance.ShowFloatingText(UIManager.Instance.intelligenceText, "+1", Color.green);
                }

                if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
                if (CampusEventManager.Instance != null && UnityEngine.Random.value < 0.35f)
                {
                    CampusEventManager.Instance.TriggerClubEvent();
                }
            });
        }
    }

    [ContextMenu("測試：社團聊天")]
    public void Action_ChatWithMembers()
    {
        Debug.Log("--- 玩家選擇：【社團教室】與社員們閒聊 ---");

        if (!PlayerManager.Instance.ConsumeStamina(1))
        {
            Debug.LogWarning("精力不足，沒力氣社交了... ");
            return;
        }

        int chaBonus = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.charisma);
        
        if (DiceRollUI.Instance != null)
        {
            DiceRollUI.Instance.StartRoll("與社員閒聊", chaBonus, CHAT_DC, (result) => 
            {
                if (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess)
                {
                    Debug.Log("💬 聊得非常投機！魅力+3，壓力-5");
                    PlayerManager.Instance.ModifyCharisma(3);
                    PlayerManager.Instance.ModifyStress(-5);

                    if (UIManager.Instance != null)
                    {
                        UIManager.Instance.ShowFloatingText(UIManager.Instance.charismaText, "+3", Color.green);
                        UIManager.Instance.ShowFloatingText(UIManager.Instance.stressText, "-5%", Color.green);
                    }
                }
                else
                {
                    Debug.Log("... 稍微尷尬，但也算混了個臉熟。魅力+1");
                    PlayerManager.Instance.ModifyCharisma(1);
                    if (UIManager.Instance != null) UIManager.Instance.ShowFloatingText(UIManager.Instance.charismaText, "+1", Color.green);
                }

                if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
                if (CampusEventManager.Instance != null && UnityEngine.Random.value < 0.35f)
                {
                    CampusEventManager.Instance.TriggerClubEvent();
                }
            });
        }
    }

    [ContextMenu("測試：社團自主練習")]
    public void Action_SelfPractice()
    {
        Debug.Log("--- 玩家選擇：【社團教室】獨自一人狂練技巧 ---");

        if (!PlayerManager.Instance.ConsumeStamina(1))
        {
            Debug.LogWarning("精力不足，強行練習只會受傷！");
            return;
        }

        int statBonus = 0;
        switch (PlayerManager.Instance.clubType)
        {
            case "Academic": statBonus = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.intelligence); break;
            case "Performance": statBonus = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.charisma); break;
            case "Sports": statBonus = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.fitness); break;
        }

        if (DiceRollUI.Instance != null)
        {
            DiceRollUI.Instance.StartRoll("自主練習", statBonus, PRACTICE_DC, (result) => 
            {
                if (result == DiceManager.RollResult.CriticalSuccess)
                {
                    Debug.Log("✨ 完美練習！獲得了質的飛躍！社團主屬性+5，壓力-10");
                    AddClubSkill(5);
                    PlayerManager.Instance.ModifyStress(-10);

                    if (UIManager.Instance != null)
                    {
                        ShowClubFloatingText(5);
                        UIManager.Instance.ShowFloatingText(UIManager.Instance.stressText, "-10%", Color.green);
                    }
                }
                else if (result == DiceManager.RollResult.Success)
                {
                    Debug.Log("✅ 練習順利，技巧精進。社團主屬性+2");
                    AddClubSkill(2);
                    if (UIManager.Instance != null) ShowClubFloatingText(2);
                }
                else if (result == DiceManager.RollResult.Failure)
                {
                    Debug.Log("❌ 練太累了，效率不佳。壓力+5");
                    PlayerManager.Instance.ModifyStress(5);
                    if (UIManager.Instance != null) UIManager.Instance.ShowFloatingText(UIManager.Instance.stressText, "+5%", Color.red);
                }
                else if (result == DiceManager.RollResult.CriticalFailure)
                {
                    Debug.Log("💀 大失敗！練習受傷了！體質-2，壓力+15");
                    PlayerManager.Instance.ModifyFitness(-2);
                    PlayerManager.Instance.ModifyStress(15);

                    if (UIManager.Instance != null)
                    {
                        UIManager.Instance.ShowFloatingText(UIManager.Instance.fitnessText, "-2", Color.red);
                        UIManager.Instance.ShowFloatingText(UIManager.Instance.stressText, "+15%", Color.red);
                    }
                }

                if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
            });
        }
    }

    private void AddClubSkill(int amount)
    {
        switch (PlayerManager.Instance.clubType)
        {
            case "Academic": PlayerManager.Instance.ModifyIntelligence(amount); break;
            case "Performance": PlayerManager.Instance.ModifyCharisma(amount); break;
            case "Sports": PlayerManager.Instance.ModifyFitness(amount); break;
        }
    }

    private void ShowClubFloatingText(int amount)
    {
        if (UIManager.Instance == null) return;

        switch (PlayerManager.Instance.clubType)
        {
            case "Academic": UIManager.Instance.ShowFloatingText(UIManager.Instance.intelligenceText, $"+{amount}", Color.green); break;
            case "Performance": UIManager.Instance.ShowFloatingText(UIManager.Instance.charismaText, $"+{amount}", Color.green); break;
            case "Sports": UIManager.Instance.ShowFloatingText(UIManager.Instance.fitnessText, $"+{amount}", Color.green); break;
        }
    }
    // ==========================================
    // 🏢 地點：辦公室 (Office)
    // ==========================================

    [ContextMenu("測試：辦公室打工")]
    public void Action_OfficeWork()
    {
        Debug.Log("--- 玩家選擇：【辦公室】處理事務打工 ---");

        if (!PlayerManager.Instance.ConsumeStamina(1))
        {
            Debug.LogWarning("精力耗盡，無法繼續工作！");
            return;
        }

        int intBonus = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.intelligence);
        int staminaBonus = PlayerManager.Instance.currentStamina > 3 ? 2 : 0; 
        int totalBonus = intBonus + staminaBonus;

        DiceManager.RollResult result = DiceManager.Instance.RollCheckDetailed(totalBonus, 12);

        switch (result)
        {
            case DiceManager.RollResult.CriticalSuccess:
                PlayerManager.Instance.ModifyMoney(250);
                Debug.Log($" 大成功！表現極佳，獲得額外獎金！(金錢 +250)");
                if (UIManager.Instance) UIManager.Instance.ShowFloatingText(UIManager.Instance.moneyText, "+250", Color.green);
                break;

            case DiceManager.RollResult.Success:
                PlayerManager.Instance.ModifyMoney(120);
                Debug.Log(" 順利完成工作，獲得報酬。(金錢 +120)");
                if (UIManager.Instance) UIManager.Instance.ShowFloatingText(UIManager.Instance.moneyText, "+120", Color.yellow);
                break;

            case DiceManager.RollResult.Failure:
                PlayerManager.Instance.ModifyMoney(50);
                Debug.Log(" 工作表現平平，只領到微薄的基本薪資。(金錢 +50)");
                if (UIManager.Instance) UIManager.Instance.ShowFloatingText(UIManager.Instance.moneyText, "+50", Color.gray);
                break;

            case DiceManager.RollResult.CriticalFailure:
                PlayerManager.Instance.ModifyMoney(-30);
                PlayerManager.Instance.ModifyStress(10);
                Debug.Log(" 大失敗！犯了嚴重錯誤，扣薪並產生壓力。(金錢 -30，壓力 +10)");
                if (UIManager.Instance) 
                {
                    UIManager.Instance.ShowFloatingText(UIManager.Instance.moneyText, "-30", Color.red);
                    UIManager.Instance.ShowFloatingText(UIManager.Instance.stressText, "+10%", Color.red);
                }
                break;
        }

        if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();

        // 30% 機率觸發辦公室隨機插曲
        if (CampusEventManager.Instance != null && UnityEngine.Random.value < 0.30f)
        {
            CampusEventManager.Instance.TriggerOfficeEvent();
        }
    }

    [ContextMenu("測試：請教學術問題")]
    public void Action_AskAcademicQuestion()
    {
        Debug.Log("--- 玩家選擇：【辦公室】向教授請教問題 ---");

        if (!PlayerManager.Instance.ConsumeStamina(1)) return;

        int intBonus = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.intelligence);
        DiceManager.RollResult result = DiceManager.Instance.RollCheckDetailed(intBonus, 15);

        if (result == DiceManager.RollResult.CriticalSuccess || result == DiceManager.RollResult.Success)
        {
            Debug.Log(" 教授耐心解說，對課程理解加深了！(課業進度 +10)");
            PlayerManager.Instance.AddStudyProgress(10);
            
            if (UIManager.Instance) 
                UIManager.Instance.ShowFloatingText(UIManager.Instance.progressText, "+10%", Color.green);
        }
        else
        {
            Debug.Log(" 教授講的太深奧，還是聽不太懂...");
            // 聽不懂可以微微增加 2 點壓力作為懲罰平衡
            PlayerManager.Instance.ModifyStress(2);
            
            if (UIManager.Instance) 
                UIManager.Instance.ShowFloatingText(UIManager.Instance.stressText, "+2%", Color.red);
        }

        if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();

        // 30% 機率觸發辦公室隨機插曲
        if (CampusEventManager.Instance != null && UnityEngine.Random.value < 0.30f)
        {
            CampusEventManager.Instance.TriggerOfficeEvent();
        }
    }
}