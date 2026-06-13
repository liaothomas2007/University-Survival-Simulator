using UnityEngine;
using TMPro;
using System.Collections;

public class FloatingText : MonoBehaviour
{
    [Header("特效設定")]
    public float moveSpeed = 50f;     // 向上飄移的速度
    public float fadeDuration = 1.2f; // 消失需要的時間 (秒)

    private TextMeshProUGUI tmpText;

    private void Awake()
    {
        tmpText = GetComponent<TextMeshProUGUI>();
    }

    // 接收要顯示的文字和顏色，並開始動畫
    public void StartFloating(string textContent, Color color)
    {
        if (tmpText == null) tmpText = GetComponent<TextMeshProUGUI>();
        
        tmpText.text = textContent;
        tmpText.color = color;
        
        // 啟動動畫協程
        StartCoroutine(FloatAndFade());
    }

    private IEnumerator FloatAndFade()
    {
        float timer = 0f;
        Color startColor = tmpText.color;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            
            // 1. 向上移動：每幀往上推一點點
            transform.position += Vector3.up * moveSpeed * Time.deltaTime;

            // 2. 逐漸透明：計算 Alpha 值從 1 變成 0
            float alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);
            tmpText.color = new Color(startColor.r, startColor.g, startColor.b, alpha);

            yield return null; // 等待下一個影格繼續執行
        }

        // 動畫播完後，銷毀這個文字物件，釋放記憶體
        Destroy(gameObject);
    }
}