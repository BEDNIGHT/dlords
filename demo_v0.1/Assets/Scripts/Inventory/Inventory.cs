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

        // Пока поддерживаем только оружие
        if (item.data is WeaponData)
        {
            // Если уже есть оружие — снимаем его
            if (Equipment.Instance.mainWeapon != null)
            {
                Equipment.Instance.mainWeapon.equipped = false;
            }

            Equipment.Instance.mainWeapon = item;
            item.equipped = true;

            Debug.Log("Экипировано: " + item.data.itemName);
        }
    }

    public void UnequipWeapon()
    {
        if (Equipment.Instance.mainWeapon == null)
            return;

        Equipment.Instance.mainWeapon.equipped = false;

        Debug.Log("Снято: " + Equipment.Instance.mainWeapon.data.itemName);

        Equipment.Instance.mainWeapon = null;
    }
}