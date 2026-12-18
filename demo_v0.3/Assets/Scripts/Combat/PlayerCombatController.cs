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
        if (Input.GetKeyDown(KeyCode.F))
            combat.Attack();
    }
}