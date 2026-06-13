using UnityEngine;
using System; // ✨ 確保能使用 Action 回呼
using Random = UnityEngine.Random; // ✨ 關鍵：解決 System.Random 與 UnityEngine.Random 的命名衝突！

// ✨ 擴充行動標籤 (放在檔案最外層)
public enum ActionType
{
    Study,
    Rest,
    Sleep,
    LibraryReview, // 複習 (加智力/進度)
    LibraryRead,   // 閱讀 (加魅力)
    LibraryBorrow, // 借閱
    LibraryReturn, // 還書
    ClassFocus,       // 認真上課
    ClassOwnStudy,    // 讀自己的書
    ClassPlayPhone,   // 玩手機
    ClassRest         // 課堂休息
}

public class CampusEventManager : MonoBehaviour
{
    public static CampusEventManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this.gameObject); }
        else { Instance = this; }
    }

    [Header("事件難度設定")]
    public int mentorDC = 12;      // 抽直屬難度
    public int rivalDC = 14;       // 遇到卷哥判定
    public int professorDC = 15;   // 教授關注判定
    public int cheatStealthDC = 16;// 作弊不被發現
    public int cheatRepentDC = 10; // 知錯能改判定

    // ==========================================
    // 🌟 系統：依據【玩家行動】與【幸運值】觸發衍生事件
    // ==========================================
    public void TriggerActionRelatedEvent(ActionType action)
    {
        float roll = Random.value;
        int luckMod = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.luck);

        // 1. 朋友邀約判定：不論做什麼，都有 15% 機率被朋友找（觸發朋友邀約會提早離開現場）
        if (roll < 0.15f)
        {
            TriggerFriendInvitationEvent(action);
            return; 
        }

        // ✨ 建立一個統一的非同步/同步後續「隨堂考判定」行動
        Action handleQuizAfterClass = () => 
        {
            if (action == ActionType.ClassFocus || action == ActionType.ClassOwnStudy || 
                action == ActionType.ClassPlayPhone || action == ActionType.ClassRest)
            {
                TriggerSuddenQuiz(); 
            }
        };

        // 2. 專屬行動衍生事件
        float eventChance = 0.30f + (luckMod * 0.05f);
        if (Random.value < eventChance)
        {
            switch (action)
            {
                case ActionType.Study: TriggerStudyExtraEvent(luckMod); handleQuizAfterClass(); break;
                case ActionType.Rest: TriggerRestExtraEvent(luckMod); handleQuizAfterClass(); break;
                case ActionType.Sleep: TriggerSleepExtraEvent(luckMod); handleQuizAfterClass(); break;
                case ActionType.LibraryReview: TriggerLibraryReviewEvent(18); handleQuizAfterClass(); break;
                case ActionType.LibraryRead: TriggerLibraryReadEvent(5); handleQuizAfterClass(); break;
                case ActionType.LibraryBorrow: TriggerLibraryBorrowEvent(); handleQuizAfterClass(); break;
                
                // 🏫 教室系列：把隨堂考當作 Action 傳進去，等真正結束再考！
                case ActionType.ClassFocus: CheckClassFocusEvents(handleQuizAfterClass); break;
                case ActionType.ClassOwnStudy: CheckClassOwnStudyEvents(handleQuizAfterClass); break;
                case ActionType.ClassPlayPhone: CheckClassPlayPhoneEvents(handleQuizAfterClass); break;
                case ActionType.ClassRest: CheckClassRestEvents(handleQuizAfterClass); break;
                
                case ActionType.LibraryReturn: handleQuizAfterClass(); break; 
            }
        }
        else
        {
            // 如果沒觸發專屬衍生事件，教室行動依然要執行隨堂考判定
            handleQuizAfterClass();
        }
    }

    // ✨ 1. 朋友邀約：用骰子低到高決定跟 現充 還是 卷哥 出去
    private void TriggerFriendInvitationEvent(ActionType currentAction)
    {
        int luckMod = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.luck);

        // 難度 8：讓好的事情（跟卷哥出去）比較容易發生
        DiceRollUI.Instance.StartRoll("朋友邀約判定", luckMod, 8, (result) => 
        {
            if (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess)
            {
                // 🎲 骰出高分：跟系上的卷哥出去
                Debug.Log("<color=lime>【朋友邀約】：卷哥邀請你一起去寫 Lab / 討論期中考題！</color>");
                PlayerManager.Instance.ModifyIntelligence(3);
                PlayerManager.Instance.ModifyStress(5);
                PlayerManager.Instance.ModifyCharisma(1);

                if (currentAction == ActionType.Study)
                {
                    Debug.Log("📖 因為本來就在讀書，卷哥的指導讓你茅塞頓開，讀書進度微幅提升！");
                    PlayerManager.Instance.AddStudyProgress(5);
                }
            }
            else
            {
                // 🎲 骰出偏低：與現充朋友出去玩
                Debug.Log("<color=orange>【朋友邀約】：現充朋友揪你夜唱、吃宵夜、打傳說！</color>");
                PlayerManager.Instance.ModifyCharisma(3);
                PlayerManager.Instance.AddStudyProgress(-8);
                
                if (Random.value < 0.5f)
                {
                    Debug.Log("🏃 過程中還被拉去打河堤籃球，體質提升了！");
                    PlayerManager.Instance.ModifyFitness(2);
                }
            }
            if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
        });
    }

    private void TriggerStudyExtraEvent(int luckMod)
    {
        // ⚠️ 這是智力與自制力判定，非純機率，維持原本邏輯
        if (PlayerManager.Instance.intelligence >= 12 && luckMod >= 1)
        {
            Debug.Log("<color=yellow>✨【讀書突發】：進入心流狀態！</color>");
            PlayerManager.Instance.AddStudyProgress(20);
            PlayerManager.Instance.ModifyWillpower(3);
            PlayerManager.Instance.ModifyStress(-5);
        }
        else
        {
            Debug.Log("<color=red>🎮【讀書突發】：自制力崩潰！</color> 打開了 Steam... 意志降下，壓力提升。");
            PlayerManager.Instance.ModifyWillpower(-2);
            PlayerManager.Instance.ModifyStress(5);
        }
    }

    // ✨ 2. 宿舍整理：改用骰子決定好壞
    private void TriggerRestExtraEvent(int luckMod)
    {
        DiceRollUI.Instance.StartRoll("宿舍整理雜務", luckMod, 8, (result) => 
        {
            Debug.Log("🧹【休息突發】：看著雜亂的宿舍，你決定順便整理雜務...");
            if (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess)
            {
                Debug.Log("✅ 整理得非常乾淨！斷捨離讓心情大好，意志增加，壓力降低！");
                PlayerManager.Instance.ModifyWillpower(2);
                PlayerManager.Instance.ModifyStress(-5);
            }
            else if (result == DiceManager.RollResult.Failure)
            {
                Debug.Log("❌ 越整理東西越多，反而踢到腳趾，根本沒休息到，壓力上升！");
                PlayerManager.Instance.ModifyStress(5);
            }
            else // CriticalFailure 大失敗
            {
                Debug.Log("🍀 雖然沒整理乾淨，但在舊外套口袋裡翻到發票，幸運值微微增加。");
                PlayerManager.Instance.ModifyLuck(1);
            }
            if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
        });
    }

    // ✨ 3. 宿舍睡眠：改用骰子決定好壞
    private void TriggerSleepExtraEvent(int luckMod)
    {
        DiceRollUI.Instance.StartRoll("睡眠品質判定", luckMod, 8, (result) => 
        {
            if (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess)
            {
                Debug.Log("<color=cyan>💤【睡眠突發】：優質深度睡眠！</color>壓力值銳減！");
                PlayerManager.Instance.ModifyStress(-25);
            }
            else if (result == DiceManager.RollResult.CriticalFailure)
            {
                Debug.Log("<color=red>🌙【睡眠突發】：嚴重失眠！</color>影響隔天精神。");
                PlayerManager.Instance.currentStamina = Mathf.Max(0, PlayerManager.Instance.currentStamina - 1);
            }
            else
            {
                Debug.Log("💭【睡眠突發】：平穩的一夜，睡得很普通。");
            }
            if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
        });
    }

    // ✨ 4. 圖書館溫習：改用骰子決定突發
    public void TriggerLibraryReviewEvent(int progressAdded)
    {
        int luckMod = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.luck);

        DiceRollUI.Instance.StartRoll("圖書館溫習狀態", luckMod, 8, (result) => 
        {
            if (result == DiceManager.RollResult.CriticalFailure)
            {
                TriggerLibraryBlackout(progressAdded);
                return;
            }

            // ⚠️ 修正人格分裂缺陷：高屬性直接觸發超頻，並 return 跳過後續雜音干擾
            if (PlayerManager.Instance.intelligence >= 14 || PlayerManager.Instance.willpower >= 14)
            {
                Debug.Log("<color=lime>⚡【圖書館超頻】：你的高屬性讓你進入深度心流！</color>");
                Debug.Log($"讀書效率翻倍！進度額外追加 {progressAdded} 點！");
                PlayerManager.Instance.AddStudyProgress(progressAdded);
                if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
                return; 
            }

            if (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess)
            {
                Debug.Log("<color=cyan>✨【圖書館突發】：太神拉，今天讀書異常順利，複雜公式一看就懂！</color>");
                Debug.Log("壓力大幅降低 10 點。");
                PlayerManager.Instance.ModifyStress(-10);
            }
            else
            {
                Debug.Log("<color=orange>😡【圖書館突發】：真的受不了咧，隔壁同學嚼口香糖跟打字聲音超級吵...</color>");
                Debug.Log("你完全無法專心！壓力+5，進度-5。");
                PlayerManager.Instance.ModifyStress(5);
                PlayerManager.Instance.AddStudyProgress(-5);
            }
            if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
        });
    }

    public void TriggerLibraryReadEvent(int progressAdded)
    {
        int luckMod = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.luck);
        float roll = Random.value;
        int currentDay = TimeManager.Instance != null ? TimeManager.Instance.currentDay : 1;
        float blackoutChance = Mathf.Clamp(0.08f - (luckMod * 0.02f), 0.02f, 0.30f);
        if (roll < blackoutChance) { TriggerLibraryBlackout(progressAdded); return; }
        if (currentDay >= 20 && Random.value < 0.15f)
        {
            Debug.Log("<color=yellow>🔥【圖書館神級突發】：考前大心臟爆發！</color> 意志+3、魅力+3。");
            PlayerManager.Instance.ModifyWillpower(3); PlayerManager.Instance.ModifyCharisma(3); return;
        }
        if (Random.value < 0.50f + (luckMod * 0.05f))
        {
            Debug.Log("<color=cyan>✨【圖書館突發】：這本課外書深深啟發了你！魅力提升 2 點。</color>");
            PlayerManager.Instance.ModifyCharisma(2);
        }
        else
        {
            Debug.Log("<color=orange>😡【圖書館突發】：旁邊有人在小聲講八卦... 壓力+5，進度-3。</color>");
            PlayerManager.Instance.ModifyStress(5); PlayerManager.Instance.AddStudyProgress(-3);
        }
    }

    public void TriggerLibraryBorrowEvent()
    {
        if (Random.value < 0.50f) { Debug.Log("📖 你借到了一本看著有些破舊的普通參考書，離開圖書館。"); return; }
        int randRoll = Random.Range(1, 11);
        if (randRoll <= 6)
        {
            Debug.Log("<color=cyan>📘【借書突發 (60%)】：你借到絕版「學長高分共筆參考書」！智力提升 2 點！</color>");
            PlayerManager.Instance.ModifyIntelligence(2);
        }
        else if (randRoll <= 9)
        {
            Debug.Log("📙【借書突發 (30%)】：你借到了一本當紅的熱門商業雜誌。");
            if (PlayerManager.Instance.studyProgress >= 50) { PlayerManager.Instance.ModifyCharisma(2); }
            else { PlayerManager.Instance.ModifyStress(8); }
        }
        else
        {
            Debug.Log("<color=purple>🔮【借書突發 (10%)】：你在架子死角翻到一本散發微光的《神祕未知古籍》！</color>");
            PlayerManager.Instance.hasMysteriousBook = true;
        }
    }

    private void TriggerLibraryBlackout(int progressToRollback)
    {
        // ✨ 修正不支援的 background 標籤，改用粗體黃字高亮
        Debug.Log("<color=yellow><b>🚨【圖書館大災難】：啪！現場突然整棟大停電！</b></color>");
        PlayerManager.Instance.AddStudyProgress(-progressToRollback);
        PlayerManager.Instance.ModifyWillpower(-2);
    }

    // ==========================================
    // 🏫 教室場景專屬：隨機突發事件（加入 Action 回呼鏈接隨堂考）
    // ==========================================

   // ✨ 加上無參數版本，讓 location 可以直接呼叫而不噴錯
public void CheckClassFocusEvents()
{
    CheckClassFocusEvents(null);
}

    public void CheckClassFocusEvents(Action onComplete)
    {
        int chaBonus = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.charisma);
        float roll = Random.value;
        float ChatChance = 0.25f + (chaBonus * 0.05f);
        if (roll < ChatChance)
        {
            Debug.Log("<color=#FF69B4>💬【課堂插曲】：旁邊的同學突然悄悄戳你問問題...</color>");
            if (PlayerManager.Instance.studyProgress >= 40 || PlayerManager.Instance.intelligence >= 12)
            {
                PlayerManager.Instance.ModifyCharisma(1); PlayerManager.Instance.ModifyLuck(1);
            }
            else { PlayerManager.Instance.ModifyStress(4); }
            onComplete?.Invoke();
            return; 
        }
        if (Random.value < 0.30f)
        {
            Debug.Log("<color=yellow>👨‍🏫【課堂插曲】：老師突然對著投影片提問：「那這位同學你來回答看看。」</color>");
            int intBonus = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.intelligence);
            if (DiceManager.Instance.RollCheck(intBonus, 12)) { PlayerManager.Instance.ModifyIntelligence(1); }
        }
        onComplete?.Invoke();
    }
    // ✨ 加上無參數版本，讓 location 可以直接呼叫而不噴錯
    public void CheckClassOwnStudyEvents()
    {
        CheckClassOwnStudyEvents(null);
    }

    public void CheckClassOwnStudyEvents(Action onComplete)
    {
        int luckMod = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.luck);
        float caughtChance = Mathf.Clamp(0.15f - (luckMod * 0.03f), 0.02f, 0.40f);
        if (Random.value < caughtChance)
        {
            Debug.Log("<color=red>🚨【課堂插曲】：糟糕！教授點名要你回答剛剛講到的觀念！壓力大增 8 點！</color>");
            PlayerManager.Instance.ModifyStress(8);
        }
        onComplete?.Invoke();
    }

    // ✨ 5. 教室玩手機：完美接收回呼，等待骰子結果結束才考小考
   // ✨ 加上無參數版本，讓 location 可以直接呼叫而不噴錯
public void CheckClassPlayPhoneEvents()
{
    CheckClassPlayPhoneEvents(null);
}

public void CheckClassPlayPhoneEvents(Action onComplete)
{
    int luckMod = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.luck);

    DiceRollUI.Instance.StartRoll("課堂滑手機事件", luckMod, 8, (result) => 
    {
        if (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess)
        {
            int earn = Random.Range(200, 1001);
            Debug.Log("<color=#00FFFF>📈【課堂插曲】：偷偷打開開戶 App 關心一下昨晚美股或台股開盤...</color>");
            Debug.Log($"<color=lime>🤑 哇靠！紅呀紅通通！你買的那檔股票大漲，資產當場增加 {earn} 元！</color>");
            PlayerManager.Instance.ModifyMoney(earn);
        }
        else if (result == DiceManager.RollResult.Failure)
        {
            Debug.Log("🥱【課堂插曲】：刷短影音刷到不知道要刷啥，甚麼事都沒發生。感覺好無聊。");
        }
        else // CriticalFailure 大失敗
        {
            if (Random.value < 0.5f)
            {
                Debug.Log("<color=red>🎮【課堂插曲】：上課打荒野亂鬥，結果隊友開局選1等艾德加直接掛網送頭！壓力+6。</color>");
                PlayerManager.Instance.ModifyStress(6);
            }
            else
            {
                int loss = Random.Range(200, 801);
                Debug.Log("<color=red>📉 綠光罩頂... 跌到跌停板了！股票大虧損 {loss} 元，心在滴血。</color>");
                PlayerManager.Instance.ModifyMoney(-loss);
            }
        }
        if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
        
        // ✨ 有傳入回呼才執行
        onComplete?.Invoke();
    });
}

    // ✨ 6. 教室休息做夢：同樣等待骰子結束才觸發小考
    // ✨ 加上無參數版本，讓 location 可以直接呼叫而不噴錯
public void CheckClassRestEvents()
{
    CheckClassRestEvents(null);
}

public void CheckClassRestEvents(Action onComplete)
{
    Debug.Log("💤【課堂插曲】：你進入了昏昏沉沉的夢鄉...");
    int luckMod = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.luck);
    
    DiceRollUI.Instance.StartRoll("課堂白日夢", luckMod, 12, (result) => 
    {
        if (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess)
        {
            Debug.Log("<color=#FFD700>🎵【白日夢】：你夢到自己樂透中了一頭獎，醒來時腦袋裡還在播放節奏：</color>");
            Debug.Log("<color=yellow>「每天累得像條狗，我想中樂透～」</color> 哼著芒果醬的歌給你帶來了神秘加持！幸運值提升 2 點！");
            PlayerManager.Instance.ModifyLuck(2);
        }
        else
        {
            Debug.Log("💭【白日夢】：只是普通的無趣夢境，醒來脖子還有點酸。");
        }
        if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
        
        // ✨ 有傳入回呼才執行
        onComplete?.Invoke();
    });
}
    // 🎯 小考判定
    public bool TriggerSuddenQuiz()
    {
        if (Random.value > 0.25f) return false; 
        Debug.Log("<color=yellow><b>📝【突襲隨堂考】：下課前十分鐘，老師突然發下單張考卷！</b></color>");
        int intBonus = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.intelligence);
        
        if (PlayerManager.Instance.studyProgress >= 50 && DiceManager.Instance.RollCheck(intBonus, 12))
        {
            Debug.Log("<color=lime>✨【小考通過】：這些題目你早就複習過了！體質+1、壓力降低 8 點！</color>");
            PlayerManager.Instance.ModifyFitness(1); PlayerManager.Instance.ModifyStress(-8);
        }
        else
        {
            if (PlayerManager.Instance.luck >= 14)
            {
                Debug.Log("<color=cyan>🍀【小考賽過】：完蛋，題目你根本不會寫！但你隨便瞎猜竟然低空飛過！（幸運-1）</color>");
                PlayerManager.Instance.ModifyLuck(-1);
            }
            else
            {
                Debug.Log("<color=red>❌【小考慘敗】：只能交白卷。強烈的挫折感讓意志降低 2 點。</color>");
                PlayerManager.Instance.ModifyWillpower(-2);
            }
        }
        return true; 
    }

    // ==========================================
    // 🍱 食堂隨機事件 (Canteen Events) - 全骰子判定
    // ==========================================
    public void TriggerCanteenEvent() => TriggerCanteenEvent(null);

    public void TriggerCanteenEvent(Action onComplete)
    {
        float eventRoll = UnityEngine.Random.value;

        if (eventRoll < 0.35f) // 1. 學長姐的愛心大排
        {
            int luckMod = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.luck);
            Debug.Log("<color=#FFA500>🍗【食堂插曲】：排隊時竟然遇到同系直屬學長在打工！</color>");

            DiceRollUI.Instance.StartRoll("學長姐的愛心大排", luckMod, 10, (result) =>
            {
                if (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess)
                {
                    Debug.Log("<color=lime>🤑 成功！「學弟來！這塊最大給你！」學長瘋狂加菜。精力+1，體質+2，壓力-10。</color>");
                    PlayerManager.Instance.RestoreStamina(1);
                    PlayerManager.Instance.ModifyFitness(2);
                    PlayerManager.Instance.ModifyStress(-10);
                }
                else
                {
                    Debug.Log("<color=orange>❌ 失敗！學長被經理在後面盯著看，只能公事公辦，甚至因為手抖少給了你一塊豆干。毫無加成。</color>");
                }
                if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
                onComplete?.Invoke();
            });
        }
        else if (eventRoll < 0.70f) // 2. 食堂阿姨的帕金森之手 (修改：改為魅力/甜言蜜語檢定)
        {
            int chaMod = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.charisma);
            Debug.Log("<color=red>🚨【食堂插曲】：點了滷肉飯，阿姨舀起肉燥準備淋上去...她的手開始抖了！快用帥哥/美女攻勢阻止她！</color>");

            DiceRollUI.Instance.StartRoll("對抗帕金森之手", chaMod, 11, (result) =>
            {
                if (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess)
                {
                    Debug.Log("<color=lime>✨ 成功！你一句「阿姨你今天看起來真年輕」讓她心花怒放，手瞬間不抖了，還多送你一塊滷豆腐！體質+2，壓力-5。</color>");
                    PlayerManager.Instance.ModifyFitness(2);
                    PlayerManager.Instance.ModifyStress(-5);
                }
                else
                {
                    Debug.Log("<color=red>💀 失敗！你的稱呼開口就叫「阿嬤」，阿姨臉一沉，手抖得比高頻震動器還厲害！肉燥全掉回鍋裡，只剩一滴湯汁淋在白飯上。壓力+10。</color>");
                    PlayerManager.Instance.ModifyStress(10);
                }
                if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
                onComplete?.Invoke();
            });
        }
        else // 3. 微波爐黑暗料理
        {
            int willMod = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.willpower);
            Debug.Log("<color=#8A2BE2>🔮【食堂插曲】：微波爐旁放著一碗神祕的起司咖哩，上面貼著「趕去實驗室，有緣人請吃」。</color>");

            DiceRollUI.Instance.StartRoll("挑戰黑暗料理", willMod, 12, (result) =>
            {
                if (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess)
                {
                    Debug.Log("<color=lime>✨ 成功！竟然意外地超級好吃！真香！你感覺全身充滿力量。體質+3，精力回滿 1 點。</color>");
                    PlayerManager.Instance.ModifyFitness(3);
                    PlayerManager.Instance.RestoreStamina(1);
                }
                else
                {
                    Debug.Log("<color=red>🤢 失敗！呃啊... 剛吞下去肚子就一陣絞痛，看來是放了三天的過期咖哩！你衝去廁所蹲了一下午。體質-2，壓力+15。</color>");
                    PlayerManager.Instance.ModifyFitness(-2);
                    PlayerManager.Instance.ModifyStress(15);
                }
                if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
                onComplete?.Invoke();
            });
        }
    }

    // ==========================================
    // 🏀 體育館隨機事件 (Stadium Events) - 全骰子判定
    // ==========================================
    public void TriggerStadiumEvent() => TriggerStadiumEvent(null);

    public void TriggerStadiumEvent(Action onComplete)
    {
        float eventRoll = UnityEngine.Random.value;

        if (eventRoll < 0.40f) // 1. 野台 3v3 遇校隊
        {
            int fitMod = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.fitness);
            Debug.Log("<color=#00FFFF>🏀【體育館插曲】：在場邊投籃時，突然被旁邊少一個人的系隊拉去報隊打 3v3！</color>");

            DiceRollUI.Instance.StartRoll("野台 3v3 報隊", fitMod, 11, (result) =>
            {
                if (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess)
                {
                    Debug.Log("<color=lime>🔥 成功！你極限後仰跳投絕殺比賽！全場歡呼！魅力+3，體質+2，心態大好壓力-5。</color>");
                    PlayerManager.Instance.ModifyCharisma(3);
                    PlayerManager.Instance.ModifyFitness(2);
                    PlayerManager.Instance.ModifyStress(-5);
                }
                else
                {
                    Debug.Log("<color=red>😭 失敗！對方防守強度拉滿，你一上場就被賞了兩個大火鍋，還吃火鍋貼。壓力+10，意志-1。</color>");
                    PlayerManager.Instance.ModifyStress(10);
                    PlayerManager.Instance.ModifyWillpower(-1);
                }
                if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
                onComplete?.Invoke();
            });
        }
        else if (eventRoll < 0.75f) // 2. 器材室的驚悚傳說
        {
            int willMod = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.willpower);
            Debug.Log("<color=#4B0082>👻【體育館插曲】：去器材室幫忙還排球，最裡面的門突然「碰」一聲關上，燈光開始閃爍...</color>");

            DiceRollUI.Instance.StartRoll("克服驚悚傳說", willMod, 12, (result) =>
            {
                if (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess)
                {
                    Debug.Log("<color=yellow>😎 成功！你冷靜下來仔細一聽，發現只是通風口風太大把門吹關。意志+3！</color>");
                    PlayerManager.Instance.ModifyWillpower(3);
                }
                else
                {
                    Debug.Log("<color=red>😱 失敗！冥冥之中彷彿聽到有人在幽幽背誦《微積分》公式！你嚇到球掉滿地狼狽逃跑。壓力+15%，意志-2。</color>");
                    PlayerManager.Instance.ModifyStress(15);
                    PlayerManager.Instance.ModifyWillpower(-2);
                }
                if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
                onComplete?.Invoke();
            });
        }
        else // 3. 健身房巨巨教練 (修改：改為意志檢定，看能不能撐過地獄訓練)
        {
            int willMod = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.willpower);
            Debug.Log("<color=#FFD700>💪【體育館插曲】：在跑步機上快要撐不下去時，旁邊一個滿身肌肉的巨巨靠了過來，對你展開魔音傳腦怒吼：「還有兩組！不要擺爛！」</color>");

            DiceRollUI.Instance.StartRoll("撐過巨巨的魔鬼特訓", willMod, 12, (result) =>
            {
                if (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess)
                {
                    Debug.Log("<color=lime>🏋️ 成功！你咬緊牙關用意志力撐完了地獄般的兩組！肌肉撕裂瘋狂成長！體質+3，意志+2。</color>");
                    PlayerManager.Instance.ModifyFitness(3);
                    PlayerManager.Instance.ModifyWillpower(2);
                }
                else
                {
                    Debug.Log("<color=red>🥵 失敗！你兩腿一軟，當場在跑步機上慘摔一個狗吃屎，社會性死亡不說還拉傷了腿。體質-1，壓力+15。</color>");
                    PlayerManager.Instance.ModifyFitness(-1);
                    PlayerManager.Instance.ModifyStress(15);
                }
                if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
                onComplete?.Invoke();
            });
        }
    }

    // ==========================================
    // ♣️ 社團教室隨機事件 (Club Events) - 全骰子判定
    // ==========================================
    public void TriggerClubEvent() => TriggerClubEvent(null);

    public void TriggerClubEvent(Action onComplete)
    {
        float eventRoll = UnityEngine.Random.value;

        if (eventRoll < 0.40f) // 1. 期末發表倒數
        {
            int statMod = 0;
            switch (PlayerManager.Instance.clubType)
            {
                case "Academic": statMod = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.intelligence); break;
                case "Performance": statMod = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.charisma); break;
                case "Sports": statMod = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.fitness); break;
            }

            Debug.Log("<color=#FF6347>🎪【社團插曲】：社長突然緊急集合大家：「聯展的企劃書被退件了，三天內要重寫！」</color>");

            DiceRollUI.Instance.StartRoll("拯救社團成果發表", statMod, 12, (result) =>
            {
                if (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess)
                {
                    Debug.Log("<color=lime>🌟 成功！你通宵帶領社員搞定全新企劃！課業與社團進度大幅提升 15 點，魅力+3！</color>");
                    PlayerManager.Instance.AddStudyProgress(15);
                    PlayerManager.Instance.ModifyCharisma(3);
                }
                else
                {
                    Debug.Log("<color=red>❌ 失敗！大家一起兩手一攤選擇擺爛。企劃開天窗，社長天天瘋狂奪命連環call。壓力狂飆 20！</color>");
                    PlayerManager.Instance.ModifyStress(20);
                }
                if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
                onComplete?.Invoke();
            });
        }
        else if (eventRoll < 0.75f) // 2. 學長姐的退社經驗
        {
            int luckMod = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.luck);
            Debug.Log("<color=#1E90FF>👴【社團插曲】：遇到大四快畢業的老人回社團找大家閒聊傳承。</color>");

            DiceRollUI.Instance.StartRoll("學長姐的經驗傳承", luckMod, 10, (result) =>
            {
                if (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess)
                {
                    Debug.Log("<color=lime>📜 成功！老人拍拍你的肩膀，偷偷給了你一本他當年的「魔鬼教授期末考古題筆記」！課業進度大躍進 25 點！</color>");
                    PlayerManager.Instance.AddStudyProgress(25);
                }
                else
                {
                    Debug.Log("<color=cyan>❌ 失敗！老人只是在吹噓當年的輝煌戰功和情史，聽得你耳朵長繭，白白浪費了時間。壓力+5。</color>");
                    PlayerManager.Instance.ModifyStress(5);
                }
                if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
                onComplete?.Invoke();
            });
        }
        else // 3. 跨社團聯誼邀約
        {
            int chaMod = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.charisma);
            Debug.Log("<color=#FF69B4>🥳【社團插曲】：隔壁熱舞社突然來敲門，邀請這週末一起去辦烤肉聯誼！</color>");

            DiceRollUI.Instance.StartRoll("跨社聯誼社交", chaMod, 10, (result) =>
            {
                if (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess)
                {
                    Debug.Log("<color=lime>✨ 成功！你在烤肉派對上幽默風趣，成為全場核心焦點！魅力+4，壓力大減 15！</color>");
                    PlayerManager.Instance.ModifyCharisma(4);
                    PlayerManager.Instance.ModifyStress(-15);
                }
                else
                {
                    Debug.Log("<color=cyan>😐 失敗！整場默默待在角落吃烤焦的甜不辣和香腸，氣氛超尷尬。壓力微幅+5。</color>");
                    PlayerManager.Instance.ModifyStress(5);
                }
                if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
                onComplete?.Invoke();
            });
        }
    }
    // ==========================================
    // 🎲 原有系統：舊版時間隨機事件總管 (完整保留)
    // ==========================================
    public void TriggerRandomEvent() 
    {
        int luckMod = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.luck);
        float badLuckChance = Mathf.Clamp(0.10f - (luckMod * 0.02f), 0.02f, 0.30f); 
        float luckyChance = Mathf.Clamp(0.10f + (luckMod * 0.02f), 0.02f, 0.40f);  

        float roll = Random.value;

        if (PlayerManager.Instance.trueLoveCount > 0 && Random.value < 0.05f)
        {
            TriggerBreakupEvent();
            return;
        }

        if (roll < badLuckChance)
        {
            TriggerBadLuckEvent();
        }
        else if (roll < badLuckChance + luckyChance)
        {
            TriggerLuckyEvent();
        }
        else if (Random.value < 0.5f) 
        {
            TriggerAcademicEvent(); 
        }
        else 
        {
            TriggerSocialEvent();   
        }
    }

    private void TriggerAcademicEvent()
    {
        int rand = Random.Range(0, 3);
        if (rand == 0) TriggerMentorEvent();
        else if (rand == 1) TriggerRivalEvent();
        else TriggerProfessorFocusEvent();
    }

    public void TriggerMentorEvent()
    {
        Debug.Log("【事件】：抽直屬學長姐");
        int chaBonus = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.charisma);
        if (DiceManager.Instance.RollCheck(chaBonus, mentorDC)) {
            PlayerManager.Instance.ModifyIntelligence(5);
        } else {
            PlayerManager.Instance.ModifyIntelligence(1);
        }
    }

    public void TriggerRivalEvent()
    {
        Debug.Log("【事件】：在圖書館遇到瘋狂讀書的卷哥");
        int willBonus = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.willpower);
        if (DiceManager.Instance.RollCheck(willBonus, rivalDC)) {
            Debug.Log("✅ 受到激勵！課業+10, 意志+2, 體力-1");
            PlayerManager.Instance.AddStudyProgress(10);
            PlayerManager.Instance.ModifyWillpower(2);
            PlayerManager.Instance.ConsumeStamina(1);
        } else {
            Debug.Log("❌ 自甘墮落... 智力-2, 意志-3");
            PlayerManager.Instance.ModifyIntelligence(-2);
            PlayerManager.Instance.ModifyWillpower(-3);
        }
    }

    public void TriggerProfessorFocusEvent()
    {
        Debug.Log("【事件】：教授上課一直盯著你");
        int willBonus = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.willpower);
        if (DiceManager.Instance.RollCheck(willBonus, professorDC)) {
            PlayerManager.Instance.ModifyIntelligence(3);
            PlayerManager.Instance.ModifyWillpower(2);
            PlayerManager.Instance.ConsumeStamina(1);
        } else {
            PlayerManager.Instance.ModifyIntelligence(-2);
            PlayerManager.Instance.ModifyCharisma(-2);
            PlayerManager.Instance.ModifyWillpower(-3);
        }
    }

    private void TriggerSocialEvent()
    {
        int rand = Random.Range(0, 2);
        if (rand == 0) ClubActivity("平日社課");
        else TriggerTrueLoveEvent("隨機");
    }

    public void JoinClub(string name, string type)
    {
        Debug.Log($"【社團博覽會】：你加入了 {name}！");
        PlayerManager.Instance.currentClub = name;
        PlayerManager.Instance.clubType = type;
        PlayerManager.Instance.ModifyCharisma(2); 
        PlayerManager.Instance.ConsumeStamina(1);
    }

    public void TriggerTrueLoveEvent(string gender)
    {
        Debug.Log($"【邂逅】：你遇到了一位心動的{gender}生！");
        PlayerManager.Instance.ModifyCharisma(1);
        PlayerManager.Instance.trueLoveCount++;
        if (PlayerManager.Instance.trueLoveCount > 1) {
            int bonus = PlayerManager.Instance.trueLoveCount * 2; 
            PlayerManager.Instance.ModifyCharisma(bonus);
            Debug.Log($"💖 海王氣場：真愛數達 {PlayerManager.Instance.trueLoveCount}，魅力額外提升！");
        }
    }

    public void ClubActivity(string activityName)
    {
        if (PlayerManager.Instance.currentClub == "無") return;
        Debug.Log($"【社團活動】：參加了 {activityName}");
        PlayerManager.Instance.ModifyCharisma(1);
        PlayerManager.Instance.ModifyWillpower(1);
        PlayerManager.Instance.ConsumeStamina(1);

        switch (PlayerManager.Instance.clubType) {
            case "Academic": PlayerManager.Instance.ModifyIntelligence(3); break;
            case "Performance": PlayerManager.Instance.ModifyCharisma(3); break;
            case "Sports": PlayerManager.Instance.ModifyFitness(3); break;
        }
    }

    public void TriggerLuckyEvent()
    {
        int eventID = Random.Range(0, 4);
        Debug.Log("<color=yellow>【幸運降臨】！</color>");
        switch (eventID)
        {
            case 0:
                int found = Random.Range(50, 201);
                Debug.Log($"💰 在飲水機旁邊撿到 {found} 元！");
                PlayerManager.Instance.ModifyMoney(found);
                break;
            case 1:
                Debug.Log("💤 教授臨時有事停課一堂！獲得休息。");
                PlayerManager.Instance.currentStamina = Mathf.Min(PlayerManager.Instance.currentStamina + 1, PlayerManager.Instance.maxStamina);
                break;
            case 2:
                Debug.Log("📖 隨手翻到的筆記剛好是考試重點！讀書進度大幅提升。");
                PlayerManager.Instance.AddStudyProgress(15);
                break;
            case 3:
                Debug.Log("🌟 幫教授跑腿，教授決定在期末加你的分數。");
                PlayerManager.Instance.ModifyWillpower(3);
                PlayerManager.Instance.AddStudyProgress(5);
                break;
        }
    }
    // ==========================================
    // 🏢 辦公室隨機事件 (Office Events) - 全骰子判定
    // ==========================================
    public void TriggerOfficeEvent() => TriggerOfficeEvent(null);

    public void TriggerOfficeEvent(Action onComplete)
    {
        float eventRoll = UnityEngine.Random.value;

        if (eventRoll < 0.35f) // 1. 幫教授處理電腦故障 (智力檢定)
        {
            int intMod = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.intelligence);
            Debug.Log("<color=#FFA500>💻【辦公室插曲】：教授的實驗室電腦突然藍白畫面，論文數據差點不見，他急得滿頭大汗！</color>");

            DiceRollUI.Instance.StartRoll("協助教授處理電腦故障", intMod, 11, (result) =>
            {
                if (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess)
                {
                    Debug.Log("<color=lime>✨ 成功！你熟練地進入安全模式修復了驅動程式，保住了論文！教授大讚你是資工天才。金錢+100，課業進度+10。</color>");
                    PlayerManager.Instance.ModifyMoney(100);
                    PlayerManager.Instance.AddStudyProgress(10);
                }
                else
                {
                    Debug.Log("<color=red>❌ 失敗！你一頓操作猛如虎，結果不小心按到格式化，實驗數據直接灰飛煙滅。教授當場血壓飆高，你頂著巨大壓力落荒而逃。壓力+20。</color>");
                    PlayerManager.Instance.ModifyStress(20);
                }
                if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
                onComplete?.Invoke();
            });
        }
        else if (eventRoll < 0.70f) // 2. 系辦助教的影印機危機 (幸運檢定)
        {
            int luckMod = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.luck);
            Debug.Log("<color=#00FFFF>🖨️【辦公室插曲】：去系辦拿資料，剛好遇到影印機大卡紙，助教正對著機器急得快哭出來...</color>");

            DiceRollUI.Instance.StartRoll("影印機卡紙救援", luckMod, 10, (result) =>
            {
                if (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess)
                {
                    Debug.Log("<color=lime>✨ 成功！你走過去死馬當活馬醫，往機殼用力一拍，卡紙竟然神奇地自己滑了出來！助教對你感激涕零，偷偷塞給你一杯星巴克。壓力-10，課業進度+5。</color>");
                    PlayerManager.Instance.ModifyStress(-10);
                    PlayerManager.Instance.AddStudyProgress(5);
                }
                else
                {
                    Debug.Log("<color=red>💀 失敗！你伸手進去扯卡紙，結果「撕拉」一聲整張紙碎在裡面，機器還突然噴出大量碳粉，把你噴得滿臉黑。壓力+12。</color>");
                    PlayerManager.Instance.ModifyStress(12);
                }
                if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
                onComplete?.Invoke();
            });
        }
        else // 3. 被教授強行推銷專題 (意志檢定)
        {
            int willMod = PlayerManager.Instance.GetStatModifier(PlayerManager.Instance.willpower);
            Debug.Log("<color=#8A2BE2>🧙‍♂️【辦公室插曲】：剛想離開辦公室，教授突然瞇起眼睛叫住你：「同學，看你很有熱情，要不要來我實驗室做專題？我這裡有幾個關於編譯器優化的題目...」</color>");

            DiceRollUI.Instance.StartRoll("應對教授的專題推銷", willMod, 13, (result) =>
            {
                if (result == DiceManager.RollResult.Success || result == DiceManager.RollResult.CriticalSuccess)
                {
                    Debug.Log("<color=lime>✨ 成功！你眼神清澈地聽完了長達一小時的魔音洗腦，靠著強大意志力保持清醒，並委婉地拒絕了。雖然疲憊但收穫了一些核心觀念。意志+3，課業進度+10。</color>");
                    PlayerManager.Instance.ModifyWillpower(3);
                    PlayerManager.Instance.AddStudyProgress(10);
                }
                else
                {
                    Debug.Log("<color=red>🤢 失敗！你雙眼無神、靈魂出竅，點頭如搗蒜。結果教授一高興，直接把你加入了下學期的黑心研究小組，每週都要開進度報告會。壓力暴增+25！</color>");
                    PlayerManager.Instance.ModifyStress(25);
                }
                if (UIManager.Instance != null) UIManager.Instance.UpdateAllUI();
                onComplete?.Invoke();
            });
        }
    }
    public void TriggerBadLuckEvent()
    {
        int eventID = Random.Range(0, 11);
        Debug.Log("<color=red>【警告】：厄運來襲！</color>");
        switch (eventID) {
            case 0:
                // ⚠️ 移除不存在的 ModifyStrength，保留其餘核心屬性扣減
                PlayerManager.Instance.ModifyIntelligence(-1);
                PlayerManager.Instance.ModifyFitness(-1); 
                PlayerManager.Instance.ModifyCharisma(-1);
                PlayerManager.Instance.ModifyWillpower(-1); 
                break;
            case 1: PlayerManager.Instance.ConsumeStamina(1); break;
            case 2: PlayerManager.Instance.ModifyIntelligence(-2); PlayerManager.Instance.ConsumeStamina(1); break;
            case 5:
                Debug.Log("🛵 騎車轉彎太快摔倒了，修車花了不少錢。");
                PlayerManager.Instance.ModifyFitness(-2);
                PlayerManager.Instance.ModifyMoney(-500); 
                break;
            case 10:
                int lost = Random.Range(100, 301);
                Debug.Log($"💸 錢包破洞，掉了 {lost} 元...");
                PlayerManager.Instance.ModifyMoney(-lost);
                break;
            default: PlayerManager.Instance.ConsumeStamina(1); break;
        }
    }

    public void TriggerDeptFeeEvent(bool willPay)
    {
        if (willPay) {
            Debug.Log("💰 繳交了系學會費，與系上關係變好。");
            PlayerManager.Instance.ModifyMoney(-1000);
            PlayerManager.Instance.ModifyCharisma(5);
        } else {
            Debug.Log("😶 拒絕繳費，感受到了一絲邊緣的氣息。");
            PlayerManager.Instance.ModifyCharisma(-3);
            PlayerManager.Instance.ModifyLuck(-1);
        }
    }

    public void TriggerBreakupEvent()
    {
        if (PlayerManager.Instance.trueLoveCount <= 0) return;
        int reason = Random.Range(1, 4);
        int n = 5; 

        Debug.Log("<color=black>【事件】：感情走到了盡頭...</color>");
        switch (reason)
        {
            case 1:
                Debug.Log("💔 因為太忙，你主提了分手。");
                PlayerManager.Instance.ModifyWillpower(-n);
                PlayerManager.Instance.ModifyCharisma(-n);
                PlayerManager.Instance.ModifyStress(-n); 
                PlayerManager.Instance.currentStamina += n; 
                break;
            case 2:
                Debug.Log("🤝 你們發現彼此不適合，決定和平分手。");
                PlayerManager.Instance.ModifyIntelligence(n);
                PlayerManager.Instance.ModifyWillpower(-n);
                PlayerManager.Instance.currentStamina += n; 
                break;
            case 3:
                Debug.Log("🔥 你發現對方出軌了！深受打擊。");
                PlayerManager.Instance.ModifyWillpower(-n);
                PlayerManager.Instance.ModifyStress(n); 
                PlayerManager.Instance.ConsumeStamina(n); 
                break;
        }
        PlayerManager.Instance.trueLoveCount--;
    }
}