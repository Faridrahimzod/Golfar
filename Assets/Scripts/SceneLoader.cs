using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    private void ResetTime()
    {
        // ВАЖНО: после паузы timeScale может остаться 0, из-за чего управление не работает
        Time.timeScale = 1f;

        // На всякий случай возвращаем курсор
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void LoadSceneByName(string sceneName)
    {
        ResetTime();
        SceneManager.LoadScene(sceneName);
    }

    public void LoadMainMenu()
    {
        ResetTime();
        SceneManager.LoadScene("MainMenu");
    }

    public void LoadLevelSelect()
    {
        ResetTime();
        SceneManager.LoadScene("LevelSelect");
    }

    public void LoadGameplay()
    {
        ResetTime();
        SceneManager.LoadScene("Gameplay");
    }

    public void RestartCurrentScene()
    {
        ResetTime();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadSkinShop()
    {
        ResetTime();
        SceneManager.LoadScene("SkinShop");
    }


    public void QuitGame()
    {
        ResetTime();
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
