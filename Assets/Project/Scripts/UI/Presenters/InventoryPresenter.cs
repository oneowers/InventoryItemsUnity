public sealed class InventoryPresenter
{
    private const int AddCoinsAmount = 50;

    private readonly InventoryModel model;
    private readonly InventoryService service;
    private readonly InventoryView inventoryView;
    private readonly HUDView hudView;
    private readonly ItemDetailsPopupView itemDetailsPopupView;
    private readonly int unlockCost;

    private int selectedSlotIndex = -1;

    public InventoryPresenter(
        InventoryModel model,
        InventoryService service,
        InventoryView inventoryView,
        HUDView hudView,
        ItemDetailsPopupView itemDetailsPopupView,
        int unlockCost)
    {
        this.model = model;
        this.service = service;
        this.inventoryView = inventoryView;
        this.hudView = hudView;
        this.itemDetailsPopupView = itemDetailsPopupView;
        this.unlockCost = unlockCost;
    }

    public void Initialize()
    {
        this.hudView.OnShootClicked += this.HandleShootClicked;
        this.hudView.OnAddAmmoClicked += this.HandleAddAmmoClicked;
        this.hudView.OnAddItemClicked += this.HandleAddItemClicked;
        this.hudView.OnRemoveItemClicked += this.HandleRemoveItemClicked;
        this.hudView.OnAddCoinsClicked += this.HandleAddCoinsClicked;

        this.inventoryView.OnUnlockRequested += this.HandleUnlockRequested;
        this.inventoryView.OnItemSelected += this.HandleItemSelected;

        this.model.OnSlotChanged += this.HandleSlotChanged;
        this.model.OnCoinsChanged += this.HandleCoinsChanged;
        this.model.OnWeightChanged += this.HandleWeightChanged;

        this.inventoryView.Initialize(this.model.Slots, this.unlockCost);
        this.inventoryView.RenderAll(this.model.Slots);
        this.hudView.SetCoins(this.model.Coins);
        this.hudView.SetWeight(this.model.TotalWeight);

        if (this.itemDetailsPopupView != null)
        {
            this.itemDetailsPopupView.Hide();
        }
    }

    private void HandleShootClicked()
    {
        this.service.ShootRandom();
    }

    private void HandleAddAmmoClicked()
    {
        this.service.AddAmmo();
    }

    private void HandleAddItemClicked()
    {
        this.service.AddRandomItem();
    }

    private void HandleRemoveItemClicked()
    {
        this.service.RemoveRandomItem();
    }

    private void HandleAddCoinsClicked()
    {
        this.service.AddCoins(AddCoinsAmount);
    }

    private void HandleUnlockRequested(int slotIndex)
    {
        this.service.TryUnlockSlot(slotIndex);
    }

    private void HandleItemSelected(int slotIndex)
    {
        SlotModel slot = this.model.Slots[slotIndex];
        if (slot == null || slot.IsEmpty || slot.IsUnlocked == false)
        {
            this.selectedSlotIndex = -1;
            if (this.itemDetailsPopupView != null)
            {
                this.itemDetailsPopupView.Hide();
            }
            return;
        }

        this.selectedSlotIndex = slotIndex;
        if (this.itemDetailsPopupView != null)
        {
            this.itemDetailsPopupView.Show(this.CreateItemDetailsViewModel(slot));
        }
    }

    private void HandleSlotChanged(SlotModel slot)
    {
        this.inventoryView.RenderSlot(slot);

        if (slot.Index != this.selectedSlotIndex)
        {
            return;
        }

        if (slot.IsEmpty || slot.IsUnlocked == false)
        {
            this.selectedSlotIndex = -1;
            if (this.itemDetailsPopupView != null)
            {
                this.itemDetailsPopupView.Hide();
            }
            return;
        }

        if (this.itemDetailsPopupView != null)
        {
            this.itemDetailsPopupView.Show(this.CreateItemDetailsViewModel(slot));
        }
    }

    private void HandleCoinsChanged(int coins)
    {
        this.hudView.SetCoins(coins);
    }

    private void HandleWeightChanged(float weight)
    {
        this.hudView.SetWeight(weight);
    }

    private ItemDetailsViewModel CreateItemDetailsViewModel(SlotModel slot)
    {
        BaseItemSO item = slot.Item;
        string detailsText = this.BuildDetailsText(item);

        return new ItemDetailsViewModel(
            item.Icon,
            item.DisplayName,
            $"Type: {this.FormatItemType(item.ItemType)}",
            $"Quantity: {slot.Quantity}",
            $"Weight: {slot.TotalWeight:0.##} ({item.WeightPerUnit:0.##} each)",
            detailsText);
    }

    private string BuildDetailsText(BaseItemSO item)
    {
        WeaponSO weapon = item as WeaponSO;
        if (weapon != null)
        {
            return $"Damage: {weapon.DamagePerShot}\nCompatible Ammo: {this.FormatAmmoType(weapon.CompatibleAmmo)}\nMax Stack: {item.MaxStackSize}";
        }

        ArmorSO armor = item as ArmorSO;
        if (armor != null)
        {
            return $"Armor Slot: {armor.ArmorSlot}\nDefense: {armor.DefenseValue}\nMax Stack: {item.MaxStackSize}";
        }

        return $"Item ID: {item.ItemId}\nMax Stack: {item.MaxStackSize}";
    }

    private string FormatItemType(ItemType itemType)
    {
        switch (itemType)
        {
            case ItemType.PistolAmmo:
                return "Pistol Ammo";
            case ItemType.RifleAmmo:
                return "Rifle Ammo";
            case ItemType.AssaultRifle:
                return "Assault Rifle";
            case ItemType.BulletproofVest:
                return "Bulletproof Vest";
            default:
                return itemType.ToString();
        }
    }

    private string FormatAmmoType(AmmoType ammoType)
    {
        switch (ammoType)
        {
            case AmmoType.Pistol:
                return "Pistol Ammo";
            case AmmoType.Rifle:
                return "Rifle Ammo";
            default:
                return ammoType.ToString();
        }
    }
}
