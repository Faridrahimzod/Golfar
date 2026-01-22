using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelCompleteUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text shotsText;

    [Header("Stars UI")]
    [SerializeField] private Image star1;
    [SerializeField] private Image star2;
    [SerializeField] private Image star3;
    [SerializeField] private Sprite starFilled;
    [SerializeField] private Sprite starEmpty;

    [Header("Stars Animation")]
    [SerializeField, Min(0f)] private float delayBetweenStars = 0.12f;
    [SerializeField, Min(1f)] private float popScale = 1.25f;
    [SerializeField, Min(0.01f)] private float popTime = 0.10f;
    [SerializeField, Min(0.01f)] private float settleTime = 0.10f;

    [SerializeField] private Vector3 baseStarScale = new Vector3(2f, 2f, 2f);
    [SerializeField] private ShotCounter shotCounter;
    [SerializeField] private BallController ball;

    private Coroutine _starsRoutine;

    private void Start()
    {
        if (panel != null) panel.SetActive(false);
    }

    public void Show()
    {
        if (panel != null) panel.SetActive(true);

        if (ball != null) ball.enabled = false;

        int shots = shotCounter != null ? shotCounter.Shots : 0;

        if (shotsText != null)
            shotsText.text = $"”дары: {shots}";

        int levelIndex = GameSession.SelectedLevel;
        int par = GetPar(levelIndex);

        int stars = CalculateStars(shots, par);

        PrepareStarsEmpty();

        // «апускаем поочередную анимацию
        if (_starsRoutine != null) StopCoroutine(_starsRoutine);
        _starsRoutine = StartCoroutine(AnimateStars(stars));
    }

    private int GetPar(int levelIndex)
    {
        var db = Resources.Load<LevelDatabase>("LevelDatabase");
        if (db == null || db.levels == null || db.levels.Count == 0) return 0;

        levelIndex = Mathf.Clamp(levelIndex, 0, db.levels.Count - 1);
        var def = db.levels[levelIndex];
        return def != null ? def.par : 0;
    }

    private int CalculateStars(int shots, int par)
    {
        if (par <= 0) return 1;

        if (shots <= par) return 3;
        if (shots <= par + 2) return 2;
        return 1;
    }

    private void PrepareStarsEmpty()
    {
        if (starFilled == null || starEmpty == null) return;

        SetupStar(star1, false);
        SetupStar(star2, false);
        SetupStar(star3, false);

        HideStar(star1);
        HideStar(star2);
        HideStar(star3);
    }

    private void SetupStar(Image img, bool filled)
    {
        if (img == null) return;
        img.sprite = filled ? starFilled : starEmpty;
        img.enabled = true;
    }

    private void HideStar(Image img)
    {
        if (img == null) return;
        img.transform.localScale = Vector3.zero;
    }

    private IEnumerator AnimateStars(int starsCount)
    {
        yield return ShowStar(star1, starsCount >= 1);
        yield return new WaitForSeconds(delayBetweenStars);

        yield return ShowStar(star2, starsCount >= 2);
        yield return new WaitForSeconds(delayBetweenStars);

        yield return ShowStar(star3, starsCount >= 3);
    }

    private IEnumerator ShowStar(Image img, bool filled)
    {
        if (img == null) yield break;

        SetupStar(img, filled);

        Vector3 from = Vector3.zero;
        Vector3 pop = baseStarScale * popScale;
        Vector3 to = baseStarScale;

        yield return ScaleRoutine(img.transform, from, pop, popTime);

        yield return ScaleRoutine(img.transform, pop, to, settleTime);
    }


    private IEnumerator ScaleRoutine(Transform tr, Vector3 from, Vector3 to, float time)
    {
        if (tr == null) yield break;

        if (time <= 0f)
        {
            tr.localScale = to;
            yield break;
        }

        float t = 0f;
        while (t < time)
        {
            t += Time.unscaledDeltaTime; // чтобы анимаци€ работала даже если когда-то будет пауза
            float k = Mathf.Clamp01(t / time);
            tr.localScale = Vector3.Lerp(from, to, k);
            yield return null;
        }

        tr.localScale = to;
    }
}
