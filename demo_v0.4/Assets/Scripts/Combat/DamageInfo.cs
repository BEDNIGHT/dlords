using UnityEngine;

[System.Serializable]
public class DamageInfo
{
    public int physicalDamage;

    public int magicDamage;

    public DamageType magicType;

    public DebuffType debuff;

    [Range(0, 100)]
    public int debuffChance;

    // Кто нанес удар
    public Character attacker;
}