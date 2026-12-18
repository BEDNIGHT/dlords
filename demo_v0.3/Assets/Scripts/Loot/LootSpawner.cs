using System.Collections.Generic;
using UnityEngine;

public static class LootSpawner
{
    public static List<ItemInstance> GenerateLoot(LootTable table)
    {
        List<ItemInstance> result = new();

        if (table == null)
            return result;

        foreach (LootEntry entry in table.loot)
        {
            if (entry.item == null)
                continue;

            float roll = Random.Range(0f, 100f);

            if (roll > entry.chance)
                continue;

            ItemInstance item = new ItemInstance(entry.item);

            item.amount = Random.Range(entry.minAmount,
                                       entry.maxAmount + 1);

            item.identified = entry.identified;

            if (entry.item.useDurability)
            {
                item.durability =
                    Random.Range(
                        Mathf.Max(1, entry.item.maxDurability / 3),
                        entry.item.maxDurability + 1);
            }

            result.Add(item);
        }

        return result;
    }
}