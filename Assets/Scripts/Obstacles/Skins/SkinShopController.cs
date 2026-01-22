using System.Collections.Generic;
using UnityEngine;

public class SkinShopController : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private Transform gridParent;
    [SerializeField] private SkinCardUI cardPrefab;

    [Header("Data")]
    [SerializeField] private SkinDatabase database;

    [Header("Navigation")]
    [SerializeField] private SceneLoader sceneLoader;

    private readonly List<SkinCardUI> _cards = new();

    private void Start()
    {
        if (database == null)
            database = Resources.Load<SkinDatabase>("SkinDatabase");

        Build();
    }

    public void Build()
    {
        for (int i = gridParent.childCount - 1; i >= 0; i--)
            Destroy(gridParent.GetChild(i).gameObject);

        _cards.Clear();

        if (database == null || database.skins == null || database.skins.Count == 0)
        {
            Debug.LogError("SkinShopController: SkinDatabase is missing or empty (Resources/SkinDatabase).");
            return;
        }

        string selectedId = SkinService.GetSelectedId();

        foreach (var s in database.skins)
        {
            if (s == null || s.sprite == null) continue;

            var card = Instantiate(cardPrefab, gridParent);
            bool isSelected = s.id == selectedId;

            card.Setup(s.id, s.title, s.sprite, isSelected, OnSelectSkin);
            _cards.Add(card);
        }
    }

    private void OnSelectSkin(string id)
    {
        SkinService.SetSelectedId(id);

        foreach (var c in _cards)
            c.SetSelected(c.SkinId == id);
    }

    public void BackToMainMenu()
    {
        if (sceneLoader != null) sceneLoader.LoadMainMenu();
    }
}
