using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    // Hàm chuyển về SplashScreen
    public void LoadSplashScreen()
    {
        SceneManager.LoadScene("Menu");
    }

    // Hàm chuyển đến Map cụ thể (ví dụ Index 6)
    public void LoadLevel(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }
}