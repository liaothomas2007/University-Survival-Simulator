using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using System; // ✨ 為了使用 Action (回呼函式)

public class DiceRollUI : MonoBehaviour
{
    public static DiceRollUI Instance;

    [Header("UI 元件")]
    public GameObject dicePanel;        // 整個擲骰畫面的背景黑底
    public TextMeshProUGUI titleText;   // 標題 (例如：讀書判定)
    public TextMeshProUGUI diceText;    // 顯示跳動的數字
    public TextMeshProUGUI resultText;  // 顯示最終總和與成功失敗
    public Button acceptButton;         // 接受結果按鈕
    public Button rerollButton;         // 消耗幸運重骰按鈕

    private Action<DiceManager.RollResult> onCompleteCallback; // 紀錄骰完後要執行的動作
    private int currentBonus;
    private int currentDC;
    private DiceManager.RollResult finalResult;

    private void Awake()
    {
        Instance = this;
        if (dicePanel != null) dicePanel.SetActive(false);
    }

    // ==========================================
    // 呼叫這個函式來啟動擲骰子畫面
    // ==========================================
    public void StartRoll(string actionName, int bonus, int dc, Action<DiceManager.RollResult> onComplete)
    {
        dicePanel.SetActive(true);
        titleText.text = $"{actionName} \n(難度: {dc})";
        currentBonus = bonus;
        currentDC = dc;
        onCompleteCallback = onComplete; // 把 LocationManager 要做的事先存起來
        
        acceptButton.gameObject.SetActive(false);
        rerollButton.gameObject.SetActive(false);
        resultText.text = "命運轉動中...";

        StartCoroutine(RollAnimationRoutine());
    }

    private IEnumerator RollAnimationRoutine()
    {
        // 1. 動畫階段：快速跳動數字 (營造緊張感)
        for (int i = 0; i < 15; i++)
        {
            diceText.text = UnityEngine.Random.Range(1, 21).ToString();
            yield return new WaitForSeconds(0.05f); // 每次跳動間隔 0.05 秒
        }

        // 2. 結算階段：真實抽出最終數字
        int roll = UnityEngine.Random.Range(1, 21);
        int total = roll + currentBonus;
        diceText.text = roll.ToString(); // 顯示最終骰面

        // 3. 判斷大成功/失敗
        if (roll == 20) finalResult = DiceManager.RollResult.CriticalSuccess;
        else if (roll == 1) finalResult = DiceManager.RollResult.CriticalFailure;
        else if (total >= currentDC) finalResult = DiceManager.RollResult.Success;
        else finalResult = DiceManager.RollResult.Failure;

        // 4. 顯示結果文字
        string sign = currentBonus >= 0 ? "+" : "";
        resultText.text = $"骰面{roll}{sign}{currentBonus}=總和{total}\n";
        
        if (finalResult == DiceManager.RollResult.CriticalSuccess || finalResult == DiceManager.RollResult.Success)
            resultText.text += "<color=green>判定成功！</color>";
        else
            resultText.text += "<color=red>判定失敗...</color>";

        // 5. 打開確認按鈕
        acceptButton.gameObject.SetActive(true);

        // ✨ 6. 幸運重骰機制：如果失敗了，且還有幸運值，就打開重骰按鈕！
        if (PlayerManager.Instance.luck > 0 && 
           (finalResult == DiceManager.RollResult.Failure || finalResult == DiceManager.RollResult.CriticalFailure))
        {
            rerollButton.gameObject.SetActive(true);
            rerollButton.GetComponentInChildren<TextMeshProUGUI>().text = $"消耗 1 幸運重骰\n(剩餘: {PlayerManager.Instance.luck})";
        }
    }

    // 點擊「接受結果」時呼叫
    public void OnAcceptClicked()
    {
        dicePanel.SetActive(false);
        onCompleteCallback?.Invoke(finalResult); // 執行原本 LocationManager 該做的事！
    }

    // 點擊「重骰」時呼叫
    public void OnRerollClicked()
    {
        PlayerManager.Instance.luck -= 1; 
        UIManager.Instance.UpdateAllUI(); // 刷新畫面左邊的幸運值
        
        acceptButton.gameObject.SetActive(false);
        rerollButton.gameObject.SetActive(false);
        resultText.text = "逆轉命運中...";
        
        // 再啟動一次骰子動畫！
        StartCoroutine(RollAnimationRoutine()); 
    }
}