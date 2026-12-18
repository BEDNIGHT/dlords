using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public int damage = 10;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        Health hp = collision.gameObject.GetComponent<Health>();

        if (hp == null)
            return;

        DamageInfo info = new DamageInfo();

        info.physicalDamage = damage;
        info.attacker = gameObject;

        hp.TakeDamage(info);
    }
}