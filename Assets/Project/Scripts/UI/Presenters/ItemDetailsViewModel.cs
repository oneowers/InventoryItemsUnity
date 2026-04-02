using UnityEngine;

public sealed class ItemDetailsViewModel
{
    public ItemDetailsViewModel(
        Sprite icon,
        string title,
        string typeText,
        string quantityText,
        string weightText,
        string detailsText)
    {
        this.Icon = icon;
        this.Title = title;
        this.TypeText = typeText;
        this.QuantityText = quantityText;
        this.WeightText = weightText;
        this.DetailsText = detailsText;
    }

    public Sprite Icon { get; }

    public string Title { get; }

    public string TypeText { get; }

    public string QuantityText { get; }

    public string WeightText { get; }

    public string DetailsText { get; }
}
