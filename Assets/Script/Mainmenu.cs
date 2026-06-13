using UnityEngine;
// 必須加入這行，才能使用場景管理功能！
using UnityEngine.SceneManagement; 

public class MainMenu : MonoBehaviour
{
    // 這是一個公開 (public) 的函式，等一下要讓按鈕來呼叫它
    public void StartGame()
    {
        Debug.Log("準備切換到主場景！");
        
        // 括號裡面的字串，必須和你主場景的名字「一模一樣」
        // 假設你們的主場景叫做 MainGame_Scene
        SceneManager.LoadScene("test_ui"); 
    }
}
