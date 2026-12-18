using UnityEngine;

[CreateAssetMenu(fileName = "New Consumable", menuName = "RPG/Items/Consumable")]
public class ConsumableData : ItemData
{
    [Header("Восстановление")]

    public int healHP;

    public int restoreMana;

    [Header("Бафы")]

    public int strengthBonus;

    public int dexterityBonus;

    public int intelligenceBonus;

    public float duration;

    [Header("Лечение эффектов")]

    public bool curePoison;

    public bool cureBurn;

    public bool cureFreeze;

    public bool cureSleep;
}