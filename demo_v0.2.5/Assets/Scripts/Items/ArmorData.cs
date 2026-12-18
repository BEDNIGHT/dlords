using UnityEngine;

[CreateAssetMenu(menuName = "RPG/Items/Armor")]
public class ArmorData : ItemData
{
    [Header("Защита")]

    public int armor;

    public int magicArmor;

    [Header("Сопротивления")]

    public int fireRes;

    public int iceRes;

    public int poisonRes;

    public int lightningRes;

    public int sleepRes;

    public int fearRes;

    public int silenceRes;
}