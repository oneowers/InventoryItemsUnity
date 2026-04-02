using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class ItemDetailsPopupView : MonoBehaviour
{
    [SerializeField]
    private Image iconImage;

    [SerializeField]
    private TextMeshProUGUI titleText;

    [SerializeField]
    private TextMeshProUGUI typeText;

    [SerializeField]
    private TextMeshProUGUI quantityText;

    [SerializeField]
    private TextMeshProUGUI weightText;

    [SerializeField]
    private TextMeshProUGUI detailsText;

    [SerializeField]
    private Button closeButton;

    private void Awake()
    {
        if (this.closeButton != null)
        {
            this.closeButton.onClick.RemoveListener(this.Hide);
            this.closeButton.onClick.AddListener(this.Hide);
        }

        this.Hide();
    }

    public void Show(ItemDetailsViewModel viewModel)
    {
        if (viewModel == null)
        {
            this.Hide();
            return;
        }

        this.gameObject.SetActive(true);

        if (this.iconImage != null)
        {
            this.iconImage.sprite = viewModel.Icon;
            this.iconImage.color = viewModel.Icon == null ? new Color(1f, 1f, 1f, 0f) : Color.white;
        }

        if (this.titleText != null)
        {
            this.titleText.text = viewModel.Title;
        }

        if (this.typeText != null)
        {
            this.typeText.text = viewModel.TypeText;
        }

        if (this.quantityText != null)
        {
            this.quantityText.text = viewModel.QuantityText;
        }

        if (this.weightText != null)
        {
            this.weightText.text = viewModel.WeightText;
        }

        if (this.detailsText != null)
        {
            this.detailsText.text = viewModel.DetailsText;
        }
    }

    public void Hide()
    {
        this.gameObject.SetActive(false);
    }
}
