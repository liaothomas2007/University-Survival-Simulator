using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    // ==========================================
    // 場景跳轉功能 (已對應最新場景檔名)
    // ==========================================

    public void EnterDorm()
    {
        // 根據之前的報錯紀錄，你們的宿舍/主測試場景應該是 test_ui
        SceneManager.LoadScene("test_ui"); 
        Debug.Log("🚗 傳送中... 目的地：宿舍");
    }

    public void EnterLibrary()
    {
        SceneManager.LoadScene("圖書館test_ui");
        Debug.Log("🚗 傳送中... 目的地：圖書館");
    }

    public void EnterOffice()
    {
        SceneManager.LoadScene("辦公室test_ui");
        Debug.Log("🚗 傳送中... 目的地：辦公室");
    }

    public void EnterStadium()
    {
        SceneManager.LoadScene("體育館test_ui");
        Debug.Log("🚗 傳送中... 目的地：體育館");
    }

    public void EnterClassroom()
    {
        SceneManager.LoadScene("教室test_ui_1");
        Debug.Log("🚗 傳送中... 目的地：教室");
    }

    public void EnterCafeteria()
    {
        SceneManager.LoadScene("食堂test_ui");
        Debug.Log("🚗 傳送中... 目的地：食堂");
    }

    public void EnterClubRoom()
    {
        SceneManager.LoadScene("社團教室test_ui");
        Debug.Log("🚗 傳送中... 目的地：社團教室");
    }

    public void EnterStore()
    {
        SceneManager.LoadScene("ShopScenes");
        Debug.Log("🚗 傳送中... 目的地：商店");
    }
}