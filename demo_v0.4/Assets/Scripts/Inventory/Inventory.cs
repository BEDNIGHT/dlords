using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Character))]
public class Inventory : MonoBehaviour
{
    [Header("Золото")]
    [SerializeField]
    private int gold = 0;

    [Header("Предметы")]
    [SerializeField]
    private List<ItemInstance> items = new();

    private Character owner;

    public Character Owner => owner;

    public IReadOnlyList<ItemInstance> Items => items;

    public int Gold => gold;

    private void Awake()
    {
        owner = GetComponent<Character>();
    }

    // -------------------------
    // ЗОЛОТО
    // -------------------------

    public void AddGold(int amount)
    {
        if (amount <= 0)
            return;

        gold += amount;
    }

    public bool RemoveGold(int amount)
    {
        if (amount <= 0)
            return false;

        if (gold < amount)
            return false;

        gold -= amount;

        return true;
    }

    public bool HasGold(int amount)
    {
        return gold >= amount;
    }

    // -------------------------
    // ПРЕДМЕТЫ
    // -------------------------

    public ItemInstance AddItem(ItemInstance newItem)
    {
        if (newItem == null || newItem.data == null)
            return null;

        // Стакуемые предметы
        if (newItem.data.stackable)
        {
            foreach (ItemInstance item in items)
            {
                if (item.data != newItem.data)
                    continue;

                if (item.amount >= item.data.maxStack)
                    continue;

                int freeSpace = item.data.maxStack - item.amount;

                int move = Mathf.Min(freeSpace, newItem.amount);

                item.amount += move;

                newItem.amount -= move;

                // Если предмет был неизвестен, а новый известен
                if (newItem.identified)
                    item.identified = true;

                if (newItem.amount <= 0)
                    return item;
            }
        }

        items.Add(newItem);

        return newItem;
    }
    
    public ItemInstance AddItem(ItemData data, bool identified = true)
    {
        if (data == null)
            return null;

        ItemInstance instance = new ItemInstance(data);

        instance.identified = identified;

        return AddItem(instance);
    }

    public void RemoveItem(ItemInstance item)
    {
        if (item == null)
            return;

        items.Remove(item);
    }

    public bool Contains(ItemData data)
    {
        foreach (ItemInstance item in items)
        {
            if (item.data == data)
                return true;
        }

        return false;
    }

    public ItemInstance Find(ItemData data)
    {
        foreach (ItemInstance item in items)
        {
            if (item.data == data)
                return item;
        }

        return null;
    }

    public void Clear()
    {
        items.Clear();
    }
}