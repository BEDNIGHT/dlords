using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Character))]
public class Equipment : MonoBehaviour
{
    private Character owner;

    private Dictionary<EquipmentSlot, ItemInstance> equipped =
        new Dictionary<EquipmentSlot, ItemInstance>();

    private void Awake()
    {
        owner = GetComponent<Character>();

        foreach (EquipmentSlot slot in System.Enum.GetValues(typeof(EquipmentSlot)))
        {
            if (slot == EquipmentSlot.None)
                continue;

            equipped[slot] = null;
        }
    }

    public ItemInstance GetItem(EquipmentSlot slot)
    {
        equipped.TryGetValue(slot, out ItemInstance item);
        return item;
    }

    public bool Equip(ItemInstance item)
    {
        if (item == null)
            return false;

        EquipmentSlot slot = item.data.slot;

        if (slot == EquipmentSlot.None)
            return false;

        // Снимаем старый предмет
        if (equipped[slot] != null)
        {
            equipped[slot].equipped = false;
        }

        equipped[slot] = item;
        item.equipped = true;

        Debug.Log(item.data.itemName + " экипирован.");

        return true;
    }

    public bool Unequip(EquipmentSlot slot)
    {
        if (!equipped.TryGetValue(slot, out ItemInstance item))
            return false;

        if (item == null)
            return false;

        item.equipped = false;
        equipped[slot] = null;

        Debug.Log(item.data.itemName + " снят.");

        return true;
    }

    public WeaponData GetWeapon()
    {
        ItemInstance weapon = GetItem(EquipmentSlot.MainWeapon);

        if (weapon == null)
            return null;

        return weapon.data as WeaponData;
    }

    public int GetArmor()
    {
        int armor = 0;

        foreach (ItemInstance item in equipped.Values)
        {
            if (item == null)
                continue;

            if (item.data is ArmorData armorData)
            {
                armor += armorData.armor;
            }
        }

        return armor;
    }

    public int GetDamage()
    {
        WeaponData weapon = GetWeapon();

        if (weapon == null)
            return 1;

        return Random.Range(weapon.minDamage,
                            weapon.maxDamage + 1);
    }
}