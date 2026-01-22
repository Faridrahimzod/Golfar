using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkinCardUI : MonoBehaviour
{
    [SerializeField] private Image previewImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private Button selectButton;
    [SerializeField] private GameObject selectedBadge;

    private string _skinId;
    private System.Action<string> _onSelect;

    public void Setup(string skinId, string title, Sprite sprite, bool isSelected, System.Action<string> onSelect)
    {
        _skinId = skinId;
        _onSelect = onSelect;

        if (previewImage != null) previewImage.sprite = sprite;
        if (nameText != null) nameText.text = title;

        if (selectedBadge != null) selectedBadge.SetActive(isSelected);

        if (selectButton != null)
        {
            selectButton.onClick.RemoveAllListeners();
            selectButton.onClick.AddListener(() => _onSelect?.Invoke(_skinId));
        }
    }

    public void SetSelected(bool selected)
    {
        if (selectedBadge != null) selectedBadge.SetActive(selected);
    }

    public string SkinId => _skinId;
}
