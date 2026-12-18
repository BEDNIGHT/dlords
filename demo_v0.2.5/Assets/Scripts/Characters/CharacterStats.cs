using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    [Header("Основные характеристики")]

    public int strength = 10;
    public int dexterity = 10;
    public int intelligence = 10;
    public int vitality = 10;

    [Header("Жизнь и мана")]

    public int maxHealth = 100;
    public int maxMana = 50;

    [Header("Защита")]

    public int armor = 0;
    public int magicArmor = 0;

    [Header("Сопротивления")]

    public int fireRes;
    public int iceRes;
    public int poisonRes;
    public int lightningRes;
    public int sleepRes;
    public int fearRes;
    public int silenceRes;

    Equipment equipment;

    void Awake()
    {
        equipment = GetComponent<Equipment>();
    }

    public int GetDamage()
    {
        int damage = strength;

        if (equipment != null)
        {
            WeaponData weapon = equipment.GetWeapon();

            if (weapon != null)
            {
                damage += Random.Range(weapon.minDamage,
                                       weapon.maxDamage + 1);
            }
        }

        return damage;
    }
}