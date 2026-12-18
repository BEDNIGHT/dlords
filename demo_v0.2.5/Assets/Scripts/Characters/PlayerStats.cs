using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Уровень")]
    public int level = 1;

    [Header("Опыт")]
    public int experience = 0;

    public int experienceToNextLevel = 100;

    public void AddExperience(int amount)
    {
        experience += amount;

        Debug.Log($"Получено опыта: {amount}");

        while (experience >= experienceToNextLevel)
        {
            experience -= experienceToNextLevel;
            LevelUp();
        }
    }

    void LevelUp()
    {
        level++;

        experienceToNextLevel += 50;

        CharacterStats stats = GetComponent<CharacterStats>();

        if (stats != null)
        {
            stats.strength++;
            stats.dexterity++;
            stats.intelligence++;
            stats.vitality++;

            stats.maxHealth += 10;
            stats.maxMana += 5;
        }

        Debug.Log($"Уровень повышен! Теперь {level}");
    }
}