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

        // Если у объекта есть характеристики — учитываем броню
        if (stats != null)
        {
            finalDamage -= stats.armor;

            if (finalDamage < 1)
                finalDamage = 1;
        }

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
}