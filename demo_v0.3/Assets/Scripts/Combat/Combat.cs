using UnityEngine;

[RequireComponent(typeof(Character))]
public class Combat : MonoBehaviour
{
    private Character character;
    private CharacterStats stats;
    private Equipment equipment;

    private void Awake()
    {
        character = GetComponent<Character>();
        stats = GetComponent<CharacterStats>();
        equipment = GetComponent<Equipment>();
    }

    public void Attack()
    {
        DamageInfo damage = new DamageInfo();

        if (stats != null)
            damage.physicalDamage = stats.GetDamage();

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

        damage.attacker = character;

        float range = 1.5f;

        if (equipment != null)
        {
            WeaponData weapon = equipment.GetWeapon();

            if (weapon != null)
                range = weapon.attackRange;
        }

        Collider2D[] hits =
            Physics2D.OverlapCircleAll(transform.position, range);

        foreach (Collider2D hit in hits)
        {
            Character target = hit.GetComponent<Character>();

            if (target == null)
                continue;

            if (target == character)
                continue;

            Health health = target.GetComponent<Health>();

            if (health == null)
                continue;

            health.TakeDamage(damage);
        }

        Debug.Log($"{character.CharacterName} атаковал.");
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