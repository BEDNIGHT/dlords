using UnityEngine;

[System.Serializable]
public class CharacterCreationData
{
    [Header("Основное")]
    public string playerName = "";

    public PlayerRace race = PlayerRace.Human;

    public Gender gender = Gender.Male;

    [Header("Стартовая предрасположенность")]
    public CharacterAffinity startingAffinity;
}