using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [Header("結算畫面 UI")]
    public TextMeshProUGUI titleText;   
    public TextMeshProUGUI detailText;  

    private void Start()
    {
        EvaluateEnding();
    }

    private void EvaluateEnding()
    {
        if (PlayerManager.Instance == null) return;

        EndingType ending = PlayerManager.Instance.currentEnding;
        int finalProgress = PlayerManager.Instance.studyProgress; 
        int finalInt = PlayerManager.Instance.intelligence;

        switch (ending)
        {
            case EndingType.StressDropOut:
                titleText.text = "精神崩潰，休學退場";
                titleText.color = Color.red;
                detailText.text = "壓力突破 100%...\n你受不了沉重的課業與人際壓力,在一個深夜打包行李離開了宿舍。\n\n大學生活,遺憾落幕";
                break;

            case EndingType.Final_Bad:
                titleText.text = "期末死當，慘遭二一";
                titleText.color = new Color(0.8f, 0.2f, 0.2f); 
                detailText.text = $"最終進度：{finalProgress}%\n最終智力:{finalInt}\n\n期末考沒過,平常也沒把進度補齊。\n教授看著成績單直搖頭,看來下學期要重修了。";
                break;

            case EndingType.Final_Normal:
                titleText.text = "驚險歐趴，平安結業";
                titleText.color = Color.yellow;
                detailText.text = $"最終進度：{finalProgress}%\n最終智力:{finalInt}\n\n雖然過程跌跌撞撞,但你勉強守住了學分。\n這就是大學生真實的日常吧!";
                break;

            case EndingType.Final_Perfect:
                titleText.text = "書卷獎得主，完美通關！";
                titleText.color = Color.green;
                detailText.text = $"最終進度：{finalProgress}%\n最終智力:{finalInt}\n\n無懈可擊的表現!進度滿分加上大考完美發揮,\n你不僅拿下全班第一,還獲得了系上的獎學金!";
                break;
        }

        // 結算完畢，消滅長生不老的大腦，確保下次重新開始是白紙
        Destroy(PlayerManager.Instance.gameObject);
        if (TimeManager.Instance != null) Destroy(TimeManager.Instance.gameObject);
    }

    // 掛在 UI 按鈕上，用來重新開始遊戲
    public void RestartGame()
    {
        SceneManager.LoadScene("StartMenu"); 
    }
}