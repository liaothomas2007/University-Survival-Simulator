using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

public class ExamMiniGameUI : MonoBehaviour
{
    public static ExamMiniGameUI Instance;

    [Header("小遊戲 UI 元件")]
    public GameObject miniGamePanel;
    public TextMeshProUGUI instructionText; 
    
    [Header("記憶按鈕設定")]
    public Button[] memoryButtons;      // 放入畫面上的 4 個按鈕
    public Color normalColor = Color.white;
    public Color highlightColor = Color.yellow; // 亮燈時的顏色

    private Action<int> onGameComplete;
    private List<int> sequence = new List<int>(); // 系統產生的亮燈順序
    private int playerStep = 0;                   // 玩家目前點到第幾個
    private bool isPlayerTurn = false;            // 是否輪到玩家點擊

    private void Awake()
    {
        Instance = this;
        if (miniGamePanel != null) miniGamePanel.SetActive(false);
    }

    // ==========================================
    // 啟動小遊戲
    // ==========================================
    public void StartMiniGame(Action<int> onComplete)
    {
        onGameComplete = onComplete;
        miniGamePanel.SetActive(true);
        
        // 初始化設定
        sequence.Clear();
        playerStep = 0;
        isPlayerTurn = false;
        
        // 確保所有按鈕都是預設顏色
        foreach (var btn in memoryButtons)
        {
            btn.GetComponent<Image>().color = normalColor;
        }

        instructionText.text = "注意看！\n記住按鈕發光的順序...";
        
        // 產生一組 4 步的隨機密碼 (你可以改數字增加難度)
        for (int i = 0; i < 4; i++)
        {
            sequence.Add(UnityEngine.Random.Range(0, memoryButtons.Length));
        }

        // 開始播亮燈動畫
        StartCoroutine(PlaySequenceAnimation());
    }

    // ==========================================
    // 系統出題亮燈動畫 (Coroutine)
    // ==========================================
    private IEnumerator PlaySequenceAnimation()
    {
        // 先等 1 秒讓玩家準備好
        yield return new WaitForSeconds(1.0f);

        // 依序點亮按鈕
        foreach (int index in sequence)
        {
            Image btnImage = memoryButtons[index].GetComponent<Image>();
            
            // 亮燈
            btnImage.color = highlightColor;
            yield return new WaitForSeconds(0.5f); // 亮著的時間
            
            // 熄燈
            btnImage.color = normalColor;
            yield return new WaitForSeconds(0.2f); // 燈與燈之間的間隔
        }

        instructionText.text = "換你了！\n請按照順序點擊按鈕！";
        isPlayerTurn = true; // 開放玩家點擊
    }

    // ==========================================
    // 玩家點擊按鈕時觸發 (需要 UI 連連看並傳入數字)
    // ==========================================
    public void OnMemoryButtonClicked(int buttonIndex)
    {
        // 如果還沒輪到玩家，或者遊戲已經結束，就不給點
        if (!isPlayerTurn) return;

        // 檢查玩家點的按鈕，是不是跟系統題目「當前步驟」的答案一樣
        if (buttonIndex == sequence[playerStep])
        {
            // 答對了這一步！
            StartCoroutine(FlashButton(buttonIndex, Color.green));
            playerStep++;

            // 檢查是不是全部都答對了
            if (playerStep >= sequence.Count)
            {
                EndMiniGame(true);
            }
        }
        else
        {
            // 答錯了！直接失敗
            StartCoroutine(FlashButton(buttonIndex, Color.red));
            EndMiniGame(false);
        }
    }

    // 點擊時閃爍一下顏色給予視覺回饋
    private IEnumerator FlashButton(int index, Color flashColor)
    {
        Image btnImage = memoryButtons[index].GetComponent<Image>();
        btnImage.color = flashColor;
        yield return new WaitForSeconds(0.3f);
        btnImage.color = normalColor;
    }

    // ==========================================
    // 遊戲結算與回呼
    // ==========================================
    private void EndMiniGame(bool isWin)
    {
        isPlayerTurn = false;
        StartCoroutine(ClosePanelDelay(isWin));
    }

    private IEnumerator ClosePanelDelay(bool isWin)
    {
        int buffBonus = 0;

        if (isWin)
        {
            instructionText.text = "<color=green>記憶力超群！加值 +3</color>";
            buffBonus = 3;
        }
        else
        {
            instructionText.text = "<color=red>腦袋突然空白...減值 -2</color>";
            buffBonus = -2;
        }

        // 稍微停頓 1.5 秒讓玩家看清楚結果再關閉畫面
        yield return new WaitForSeconds(1.5f);

        miniGamePanel.SetActive(false);
        onGameComplete?.Invoke(buffBonus); // 把加減值傳回去給骰子系統
    }
}