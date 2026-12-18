using UnityEngine;

public class Equipment : MonoBehaviour
{
    public static Equipment Instance;

    [Header("Оружие")]
    public ItemInstance mainWeapon;
    public ItemInstance offHand;

    [Header("Броня")]
    public ItemInstance helmet;
    public ItemInstance chest;
    public ItemInstance gloves;
    public ItemInstance pants;
    public ItemInstance boots;

    [Header("Украшения")]
    public ItemInstance ring1;
    public ItemInstance ring2;
    public ItemInstance necklace;
    public ItemInstance belt;

    void Awake()
    {
        Instance = this;
    }

    public WeaponData GetWeapon()
    {
        if (mainWeapon == null)
            return null;

        return mainWeapon.data as WeaponData;
    }

    public int GetArmor()
    {
        int armor = 0;

        if (helmet?.data is ArmorData h)
            armor += h.armor;

        if (chest?.data is ArmorData c)
            armor += c.armor;

        if (gloves?.data is ArmorData g)
            armor += g.armor;

        if (pants?.data is ArmorData p)
            armor += p.armor;

        if (boots?.data is ArmorData b)
            armor += b.armor;

        return armor;
    }

    public int GetDamage()
    {
        WeaponData weapon = GetWeapon();

        if (weapon == null)
            return 1;

        return Random.Range(weapon.minDamage, weapon.maxDamage + 1);
    }

        public void Equip(ItemInstance item)
    {
        if (item == null)
            return;

        if (item.data is WeaponData)
        {
            Equipment.Instance.mainWeapon = item;

            item.equipped = true;

            Debug.Log(item.data.itemName + " экипирован");
        }
    }

    public void UnequipWeapon()
    {
        if (Equipment.Instance.mainWeapon == null)
            return;

        Equipment.Instance.mainWeapon.equipped = false;

        Debug.Log(Equipment.Instance.mainWeapon.data.itemName + " снят");

        Equipment.Instance.mainWeapon = null;
    }
}