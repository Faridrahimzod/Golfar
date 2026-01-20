using TMPro;
using UnityEngine;

public class HUDController : MonoBehaviour
{
    [SerializeField] private TMP_Text shotsText;
    [SerializeField] private TMP_Text recordText;

    [SerializeField] private ShotCounter shotCounter;

    private int level;

    private void Start()
    {
        level = GameSession.SelectedLevel;

        UpdateRecordText();

        // Подписаться на изменение ударов
        if (shotCounter != null)
        {
            shotCounter.ShotsChanged += OnShotsChanged;
            OnShotsChanged(shotCounter.Shots); 
        }
    }

    private void OnDestroy()
    {
        if (shotCounter != null)
            shotCounter.ShotsChanged -= OnShotsChanged;
    }

    private void OnShotsChanged(int shots)
    {
        if (shotsText != null)
            shotsText.text = $"Удары: {shots}";
    }

    public void UpdateRecordText()
    {
        int record = RecordService.GetRecord(level);
        if (recordText != null)
            recordText.text = record == 0 ? "Рекорд: -" : $"Рекорд: {record}";
    }
}
