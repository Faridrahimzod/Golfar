using TMPro;
using UnityEngine;

public class LevelCompleteUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;         
    [SerializeField] private TMP_Text shotsText;       
    [SerializeField] private TMP_Text starsText;       
    [SerializeField] private ShotCounter shotCounter;  
    [SerializeField] private BallController ball;      

    private void Start()
    {
        if (panel != null) panel.SetActive(false);
    }

    public void Show()
    {
        if (panel != null) panel.SetActive(true);

        // ќтключаем управление м€чом после победы
        if (ball != null) ball.enabled = false;

        // ѕишем количество ударов
        if (shotsText != null && shotCounter != null)
            shotsText.text = $"”дары: {shotCounter.Shots}";

        // «вЄзды пока заглушка
        if (starsText != null)
            starsText.text = "          ***";
    }
}
