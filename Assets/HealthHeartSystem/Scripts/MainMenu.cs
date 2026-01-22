using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Кнопка "Играть"
    public void PlayGame()
    {
        SceneManager.LoadScene("Demo"); // имя сцены с игрой
    }

    // Кнопка "Настройки" (пока заглушка)
    public void OpenSettings()
    {
        Debug.Log("Настройки открыты");
    }

    // Кнопка "Выйти"
    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
