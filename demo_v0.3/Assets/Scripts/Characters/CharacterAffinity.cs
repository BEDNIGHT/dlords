using UnityEngine;

[CreateAssetMenu(menuName = "RPG/Character/Affinity")]
public class CharacterAffinity : ScriptableObject
{
    [Header("Основное")]
    public string affinityName;

    [TextArea]
    public string description;

    public Sprite icon;

    [Header("Развитие")]
    public CharacterAffinity[] unlocks;

    [Header("Бонусы")]
    public int strength;

    public int dexterity;

    public int vitality;

    public int intelligence;

    public int wisdom;
}