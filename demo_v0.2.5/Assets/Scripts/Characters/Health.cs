using UnityEngine;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;

    public bool givesExperience = false;
    public int experienceReward = 50;

    private int currentHealth;

    private CharacterStats stats;

    void Start()
    {
        currentHealth = maxHealth;
        stats = GetComponent<CharacterStats>();
    }

    // Старый метод оставляем для совместимости
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        Debug.Log($"{gameObject.name} получил {damage} урона. HP: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // Новый метод
    public void TakeDamage(DamageInfo damage)
    {
        int finalDamage = damage.physicalDamage;

        int armor = 0;

        // Базовая броня персонажа
        if (stats != null)
            armor += stats.armor;

        // Броня от экипировки
        Equipment eq = GetComponent<Equipment>();

        if (eq != null)
            armor += eq.GetArmor();

        finalDamage -= armor;

        if (finalDamage < 1)
            finalDamage = 1;

        Debug.Log($"Броня: {armor} | Получено урона: {finalDamage}");

        TakeDamage(finalDamage);
    }

    void Die()
    {
        if (givesExperience)
        {
            PlayerStats player = FindAnyObjectByType<PlayerStats>();

            if (player != null)
                player.AddExperience(experienceReward);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.goblinDead = true;
                GameManager.Instance.CheckWin();
            }
        }

        Destroy(gameObject);
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }
}