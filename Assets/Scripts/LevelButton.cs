using UnityEngine;

public class LevelButton : MonoBehaviour
{
    [SerializeField] private int levelNumber = 1;          // Номер уровня для этой кнопки
    [SerializeField] private SceneLoader sceneLoader;       // Ссылка на загрузчик сцен

    public void OnClick()
    {
        GameSession.SelectedLevel = levelNumber;            // Запоминаем выбранный уровень
        sceneLoader.LoadGameplay();                         // Переходим в Gameplay
    }
}
