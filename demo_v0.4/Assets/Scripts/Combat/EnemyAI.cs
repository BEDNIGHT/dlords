using UnityEngine;

[RequireComponent(typeof(Character))]
[RequireComponent(typeof(Combat))]
[RequireComponent(typeof(TargetDetector))]
public class EnemyAI : MonoBehaviour
{
    [Header("Движение")]
    public float speed = 2f;

    [Header("Дистанции")]
    public float attackDistance = 1.3f;

    [Header("Атака")]
    public float attackCooldown = 1f;

    private Character self;
    private Character target;

    private Combat combat;
    private TargetDetector detector;

    private float attackTimer;

    private void Awake()
    {
        self = GetComponent<Character>();
        combat = GetComponent<Combat>();
        detector = GetComponent<TargetDetector>();
    }

    private void Update()
    {
        FindTarget();

        if (target == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            target.transform.position);

        Vector2 direction =
            (target.transform.position - transform.position).normalized;

        if (distance > attackDistance)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                target.transform.position,
                speed * Time.deltaTime);

            return;
        }

        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0f)
        {
            combat.Attack(direction);
            attackTimer = attackCooldown;
        }
    }

    private void FindTarget()
    {
        target = null;

        float bestDistance = float.MaxValue;

        foreach (Character character in detector.Targets)
        {
            if (character == null)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                character.transform.position);

            if (distance < bestDistance)
            {
                bestDistance = distance;
                target = character;
            }
        }
    }
}