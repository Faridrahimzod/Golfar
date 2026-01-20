using UnityEngine;

public class LevelSelectController : MonoBehaviour
{
    [SerializeField] private Transform contentParent;
    [SerializeField] private LevelButtonUI buttonPrefab;
    [SerializeField] private SceneLoader sceneLoader;

    private void Start()
    {
        Build();
    }

    public void Build()
    {
        for (int i = contentParent.childCount - 1; i >= 0; i--)
            Destroy(contentParent.GetChild(i).gameObject);

        var db = Resources.Load<LevelDatabase>("LevelDatabase");
        if (db == null)
        {
            Debug.LogError("LevelSelectController: LevelDatabase not found in Resources.");
            return;
        }

        for (int i = 0; i < db.levels.Count; i++)
        {
            var def = db.levels[i];
            bool unlocked = UnlockService.IsUnlocked(i);

            var btn = Instantiate(buttonPrefab, contentParent);
            btn.Setup(i, def, unlocked, sceneLoader);
        }
    }
}
