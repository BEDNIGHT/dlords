using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Character))]
public class PlayerCharacter : MonoBehaviour
{
    [Header("Персонаж")]
    [SerializeField] private Character character;

    [Header("Игрок")]
    [SerializeField] private string playerName = "";

    [SerializeField] private PlayerRace race;

    [SerializeField] private Gender gender;

    [Header("Предрасположенности")]
    [SerializeField] private List<CharacterAffinity> affinities = new();

    public Character Character => character;

    public string PlayerName
    {
        get => playerName;
        set
        {
            playerName = value;

            if (character != null)
                character.CharacterName = value;
        }
    }

    public PlayerRace Race => race;

    public Gender Gender => gender;

    public IReadOnlyList<CharacterAffinity> Affinities => affinities;

    private void Awake()
    {
        if (character == null)
            character = GetComponent<Character>();

        if (!string.IsNullOrWhiteSpace(playerName))
            character.CharacterName = playerName;
    }

    public bool HasAffinity(CharacterAffinity affinity)
    {
        return affinities.Contains(affinity);
    }

    public void AddAffinity(CharacterAffinity affinity)
    {
        if (affinity == null)
            return;

        if (affinities.Contains(affinity))
            return;

        affinities.Add(affinity);
    }

    public void ApplyCreationData(CharacterCreationData data)
    {
        if (data == null)
            return;

        PlayerName = data.playerName;

        race = data.race;

        gender = data.gender;

        affinities.Clear();

        if (data.startingAffinity != null)
            affinities.Add(data.startingAffinity);
    }
}