using System.Collections;
using UnityEngine;

public class GameplayFlow : MonoBehaviour
{
    [SerializeField] private LevelCompleteUI completeUI;
    [SerializeField] private ShotCounter shotCounter;
    [SerializeField] private HUDController hud;

    private HoleTrigger hole;

    private void OnEnable()
    {
        StartCoroutine(BindHoleNextFrame());
    }

    private IEnumerator BindHoleNextFrame()
    {
        // ждём, пока GameplayLevelLoader успеет создать уровень
        yield return null;

        hole = FindFirstObjectByType<HoleTrigger>();    
        if (hole != null) hole.OnHole += OnLevelCompleted;
        else Debug.LogError("GameplayFlow: HoleTrigger not found in scene (after level load).");
    }

    private void OnDisable()
    {
        if (hole != null) hole.OnHole -= OnLevelCompleted;
    }

    private void OnLevelCompleted()
    {
        int level = GameSession.SelectedLevel;
        int shots = shotCounter != null ? shotCounter.Shots : 0;

        RecordService.TryUpdateRecord(level, shots);
        // Открываем следующий уровень
        UnlockService.Unlock(level + 1);


        if (hud != null) hud.UpdateRecordText();
        if (completeUI != null) completeUI.Show();
    }
}
