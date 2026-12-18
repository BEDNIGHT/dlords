using UnityEngine;

[RequireComponent(typeof(Character))]
public class Combat : MonoBehaviour
{
    [Header("Проверка препятствий")]
    [SerializeField]
    private LayerMask obstacleMask;

    private Character character;
    private CharacterStats stats;
    private Equipment equipment;

    private void Awake()
    {
        character = GetComponent<Character>();
        stats = GetComponent<CharacterStats>();
        equipment = GetComponent<Equipment>();
    }

    public void Attack(Vector2 attackDirection)
    {
        if (attackDirection == Vector2.zero)
            return;

        attackDirection.Normalize();

        DamageInfo damage = new DamageInfo();

        if (stats != null)
            damage.physicalDamage = stats.GetDamage();

        damage.attacker = character;

        float range = 1.5f;
        float attackAngle = 90f;

        if (equipment != null)
        {
            WeaponData weapon = equipment.GetWeapon();

            if (weapon != null)
            {
                damage.magicDamage = weapon.magicDamage;
                damage.magicType = weapon.magicType;
                damage.debuff = weapon.debuff;
                damage.debuffChance = weapon.debuffChance;

                range = weapon.attackRange;

                // Когда появится поле в WeaponData
                // attackAngle = weapon.attackAngle;
            }
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range);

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

            Vector2 toTarget =
                (target.transform.position - transform.position);

            float distance = toTarget.magnitude;

            if (distance <= 0.01f)
                continue;

            Vector2 targetDirection = toTarget.normalized;

            // Проверяем сектор атаки
            float angle = Vector2.Angle(attackDirection, targetDirection);

            if (angle > attackAngle * 0.5f)
                continue;

            // Проверяем стену между атакующим и целью
            RaycastHit2D wallHit = Physics2D.Raycast(
                transform.position,
                targetDirection,
                distance,
                obstacleMask);

            if (wallHit.collider != null)
            {
                Debug.DrawRay(
                    transform.position,
                    targetDirection * distance,
                    Color.yellow,
                    0.5f);

                continue;
            }

            Debug.DrawRay(
                transform.position,
                targetDirection * distance,
                Color.green,
                0.5f);

            health.TakeDamage(damage);
        }

#if UNITY_EDITOR
        Debug.DrawRay(
            transform.position,
            attackDirection * range,
            Color.red,
            0.5f);
#endif
    }

    private void OnDrawGizmosSelected()
    {
        float range = 1.5f;

        Equipment eq = GetComponent<Equipment>();

        if (eq != null)
        {
            WeaponData weapon = eq.GetWeapon();

            if (weapon != null)
                range = weapon.attackRange;
        }

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}