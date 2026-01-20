using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelButtonUI : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text recordText;
    [SerializeField] private GameObject lockedOverlay;

    private int _levelIndex;
    private SceneLoader _sceneLoader;
    private bool _canPlay;

    public void Setup(int levelIndex, LevelDefinition def, bool unlocked, SceneLoader sceneLoader)
    {
        _levelIndex = levelIndex;
        _sceneLoader = sceneLoader;

        bool ready = def != null && def.levelPrefab != null;
        _canPlay = unlocked && ready;

        // Заголовок для grid
        if (titleText != null)
            titleText.text = (levelIndex + 1).ToString();

        // Рекорд
        if (recordText != null)
        {
            int best = RecordService.GetRecord(levelIndex);
            recordText.text = best > 0 ? $"Рекорд: {best}" : "Рекорд: -";
        }

        // Оверлей показываем если уровень нельзя запускать (locked или не готов)
        if (lockedOverlay != null)
            lockedOverlay.SetActive(!_canPlay);

        if (button != null)
            button.interactable = _canPlay;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        if (!_canPlay) return;

        GameSession.SelectedLevel = _levelIndex;
        _sceneLoader.LoadGameplay();
    }
}
