using UnityEngine;

[RequireComponent(typeof(Character))]
public class Health : MonoBehaviour
{
    [Header("Жизнь")]
    public int maxHealth = 100;

    private int currentHealth;

    private Character character;
    private CharacterStats stats;
    private Equipment equipment;

    private void Awake()
    {
        character = GetComponent<Character>();
        stats = GetComponent<CharacterStats>();
        equipment = GetComponent<Equipment>();

        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        Debug.Log($"{gameObject.name} получил {damage} урона. HP: {currentHealth}");

        if (currentHealth <= 0)
            Die();
    }

    public void TakeDamage(DamageInfo damage)
    {
        int finalDamage = damage.physicalDamage;

        int armor = 0;

        if (stats != null)
            armor += stats.armor;

        if (equipment != null)
            armor += equipment.GetArmor();

        finalDamage -= armor;

        if (finalDamage < 1)
            finalDamage = 1;

        Debug.Log($"Броня: {armor} | Получено урона: {finalDamage}");

        TakeDamage(finalDamage);

        // Здесь позже:
        // дебаффы
        // магический урон
        // сопротивления
        // криты
        // блок
    }

    private void Die()
    {
        Debug.Log($"{character.CharacterName} погиб.");

        // Пока просто удаляем объект.
        // Позже здесь будет событие смерти.
        Destroy(gameObject);
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }
}