using UnityEngine;

public class GameplayLevelLoader : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private Transform levelContainer;
    [SerializeField] private Transform ball;

    private GameObject _instance;

    private void Start()
    {
        LoadSelectedLevel();
    }

    public void LoadSelectedLevel()
    {
        int index = GameSession.SelectedLevel;
        LoadLevelByIndex(index);
    }

    public void LoadLevelByIndex(int index)
    {
        var db = Resources.Load<LevelDatabase>("LevelDatabase");
        if (db == null)
        {
            Debug.LogError("GameplayLevelLoader: LevelDatabase not found in Resources.");
            return;
        }

        if (db.levels == null || db.levels.Count == 0)
        {
            Debug.LogError("GameplayLevelLoader: LevelDatabase is empty.");
            return;
        }

        index = Mathf.Clamp(index, 0, db.levels.Count - 1);

        var def = db.levels[index];
        if (def == null || def.levelPrefab == null)
        {
            Debug.LogError($"GameplayLevelLoader: LevelDefinition or prefab missing at index {index}.");
            return;
        }

        // Очистка контейнера
        for (int i = levelContainer.childCount - 1; i >= 0; i--)
            Destroy(levelContainer.GetChild(i).gameObject);

        // Инстанс уровня
        _instance = Instantiate(def.levelPrefab, levelContainer);

        // Ищем StartPoint
        Transform start = _instance.transform.Find("StartPoint");
        if (start == null)
        {
            Debug.LogError("GameplayLevelLoader: StartPoint not found in level prefab.");
            return;
        }

        // Ставим шар на старт и сбрасываем физику
        ball.position = start.position;

        var rb = ball.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }
}
