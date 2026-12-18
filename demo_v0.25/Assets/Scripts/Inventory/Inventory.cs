using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance;

    public List<ItemInstance> items = new();

    void Awake()
    {
        Instance = this;
    }

    public ItemInstance AddItem(ItemData data)
    {
        ItemInstance item = new ItemInstance
        {
            data = data,
            equipped = false
        };

        items.Add(item);

        Debug.Log("Получен предмет: " + data.itemName);

        return item;
    }

    public void RemoveItem(ItemInstance item)
    {
        if (items.Contains(item))
            items.Remove(item);
    }

    public bool Contains(ItemInstance item)
    {
        return items.Contains(item);
    }

    // ===== ЭКИПИРОВКА =====

    public void Equip(ItemInstance item)
    {
        if (item == null)
            return;

        // Снимаем флаг "надето" со старого предмета в этом же слоте
        void ReplaceSlot(ref ItemInstance current)
        {
            if (current != null)
                current.equipped = false;

            current = item;
            current.equipped = true;
        }

        switch (item.data.slot)
        {
            case EquipmentSlot.MainWeapon:
                ReplaceSlot(ref Equipment.Instance.mainWeapon);
                break;

            case EquipmentSlot.OffHand:
                ReplaceSlot(ref Equipment.Instance.offHand);
                break;

            case EquipmentSlot.Helmet:
                ReplaceSlot(ref Equipment.Instance.helmet);
                break;

            case EquipmentSlot.Chest:
                ReplaceSlot(ref Equipment.Instance.chest);
                break;

            case EquipmentSlot.Gloves:
                ReplaceSlot(ref Equipment.Instance.gloves);
                break;

            case EquipmentSlot.Pants:
                ReplaceSlot(ref Equipment.Instance.pants);
                break;

            case EquipmentSlot.Boots:
                ReplaceSlot(ref Equipment.Instance.boots);
                break;

            case EquipmentSlot.Belt:
                ReplaceSlot(ref Equipment.Instance.belt);
                break;

            case EquipmentSlot.Necklace:
                ReplaceSlot(ref Equipment.Instance.necklace);
                break;

            case EquipmentSlot.Ring:
                // Пока одно кольцо. Позже сделаем два.
                ReplaceSlot(ref Equipment.Instance.ring1);
                break;

            default:
                Debug.Log("Этот предмет нельзя экипировать.");
                return;
        }

        Debug.Log("Экипировано: " + item.data.itemName);
    }

    public void Unequip(ItemInstance item)
    {
        if (item == null)
            return;

        switch (item.data.slot)
        {
            case EquipmentSlot.MainWeapon:
                if (Equipment.Instance.mainWeapon == item)
                    Equipment.Instance.mainWeapon = null;
                break;

            case EquipmentSlot.Helmet:
                if (Equipment.Instance.helmet == item)
                    Equipment.Instance.helmet = null;
                break;

            case EquipmentSlot.Chest:
                if (Equipment.Instance.chest == item)
                    Equipment.Instance.chest = null;
                break;

            case EquipmentSlot.Gloves:
                if (Equipment.Instance.gloves == item)
                    Equipment.Instance.gloves = null;
                break;

            case EquipmentSlot.Pants:
                if (Equipment.Instance.pants == item)
                    Equipment.Instance.pants = null;
                break;

            case EquipmentSlot.Boots:
                if (Equipment.Instance.boots == item)
                    Equipment.Instance.boots = null;
                break;

            case EquipmentSlot.Belt:
                if (Equipment.Instance.belt == item)
                    Equipment.Instance.belt = null;
                break;

            case EquipmentSlot.Necklace:
                if (Equipment.Instance.necklace == item)
                    Equipment.Instance.necklace = null;
                break;

            case EquipmentSlot.Ring:
                if (Equipment.Instance.ring1 == item)
                    Equipment.Instance.ring1 = null;
                break;
        }

        item.equipped = false;

        Debug.Log("Снято: " + item.data.itemName);
    }
}