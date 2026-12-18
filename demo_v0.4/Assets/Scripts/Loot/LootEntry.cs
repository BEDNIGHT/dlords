using System;
using UnityEngine;

[Serializable]
public class LootEntry
{
    [Header("Предмет")]
    public ItemData item;

    [Header("Количество")]
    public int minAmount = 1;
    public int maxAmount = 1;

    [Header("Шанс (%)")]
    [Range(0,100)]
    public float chance = 100;

    [Header("Идентификация")]
    public bool identified = true;
}