using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    private CharacterStats stats;
    private Equipment equipment;

    void Awake()
    {
        stats = GetComponent<CharacterStats>();
        equipment = GetComponent<Equipment>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            Attack();
        }
    }

    void Attack()
    {
        // Создаем информацию об ударе
        DamageInfo damage = new DamageInfo();

        if (stats != null)
        {
            damage.physicalDamage = stats.GetDamage();
        }

        // Если оружие магическое — добавляем магический урон
        if (equipment != null)
        {
            WeaponData weapon = equipment.GetWeapon();

            if (weapon != null)
            {
                damage.magicDamage = weapon.magicDamage;
                damage.magicType = weapon.magicType;
                damage.debuff = weapon.debuff;
                damage.debuffChance = weapon.debuffChance;
            }
        }

        damage.attacker = gameObject;

        // Дальность атаки
        float range = 1.5f;

        if (equipment != null)
        {
            WeaponData weapon = equipment.GetWeapon();

            if (weapon != null)
            {
                range = weapon.attackRange;
            }
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range);

        foreach (Collider2D hit in hits)
        {
            if (!hit.CompareTag("Enemy"))
                continue;

            Health hp = hit.GetComponent<Health>();

            if (hp != null)
            {
                hp.TakeDamage(damage);
            }
        }

        Debug.Log($"Удар! Физический: {damage.physicalDamage}, Магический: {damage.magicDamage}");
    }

    private void OnDrawGizmosSelected()
    {
        float range = 1.5f;

        Equipment eq = GetComponent<Equipment>();

        if (eq != null && eq.GetWeapon() != null)
            range = eq.GetWeapon().attackRange;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}