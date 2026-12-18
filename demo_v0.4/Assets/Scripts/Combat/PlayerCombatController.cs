using UnityEngine;

[RequireComponent(typeof(Combat))]
public class PlayerInputCombat : MonoBehaviour
{
    private Combat combat;

    private void Awake()
    {
        combat = GetComponent<Combat>();
    }

    private void Update()
    {
        if (GameInput.Instance.AttackPressed)
        {
            Vector2 dir =
                GameInput.Instance.GetAimDirection(transform.position);

            combat.Attack(dir);
        }
    }
}