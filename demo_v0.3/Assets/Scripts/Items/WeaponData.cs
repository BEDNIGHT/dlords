using UnityEngine;

[CreateAssetMenu(menuName = "RPG/Items/Weapon")]
public class WeaponData : ItemData
{
    [Header("Физический урон")]

    public int minDamage = 5;
    public int maxDamage = 8;

    [Header("Магический урон")]

    public DamageType magicType;

    public int magicDamage = 0;

    [Header("Дебафф")]

    public DebuffType debuff;

    [Range(0,100)]
    public int debuffChance = 0;

    [Header("Бой")]

    public float attackRange = 1.5f;

    public float attackSpeed = 1f;

    [Header("Требования")]

    public int requiredStrength;

    public int requiredDexterity;

    public int requiredSkill;
}