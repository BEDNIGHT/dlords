using System;

[Serializable]
public class ItemInstance
{
    public ItemData data;

    public bool identified;

    public bool equipped;

    public int amount = 1;

    public int durability;

    public int currentEnergy;

    public int maxEnergy;

    public ItemInstance()
    {

    }

    public ItemInstance(ItemData data)
    {
        this.data = data;

        identified = !data.isQuestItem;

        if (data.useDurability)
            durability = data.maxDurability;
    }

    public bool CanPerform(ItemAction action)
    {
        switch (action)
        {
            case ItemAction.Drop:
            case ItemAction.Destroy:
            case ItemAction.Sell:
                return !data.isQuestItem;

            case ItemAction.Equip:
                return data.slot != EquipmentSlot.None;

            case ItemAction.Unequip:
                return equipped;

            case ItemAction.Repair:
                return data.useDurability;

            case ItemAction.Identify:
                return !identified;

            default:
                return true;
        }
    }

        public string DisplayName
    {
        get
        {
            if (identified)
                return data.itemName;

            switch (data.itemType)
            {
                case ItemType.Weapon:
                    return "Неизвестное оружие";

                case ItemType.Shield:
                    return "Неизвестный щит";

                case ItemType.Helmet:
                    return "Неизвестный шлем";

                case ItemType.Armor:
                    return "Неизвестная броня";

                case ItemType.Gloves:
                    return "Неизвестные перчатки";

                case ItemType.Pants:
                    return "Неизвестные поножи";

                case ItemType.Boots:
                    return "Неизвестные ботинки";

                case ItemType.Belt:
                    return "Неизвестный пояс";

                case ItemType.Necklace:
                    return "Неизвестный амулет";

                case ItemType.Ring:
                    return "Неизвестное кольцо";

                default:
                    return "Неизвестный предмет";
            }
        }
    }

        public string DisplayDescription
    {
        get
        {
            if (!identified)
                return "Этот предмет необходимо исследовать.";

            return data.description;
        }
    }
}