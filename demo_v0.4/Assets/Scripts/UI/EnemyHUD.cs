using UnityEngine;

public class EnemyHUD : MonoBehaviour
{
    private Health health;

    void Start()
    {
        health = GetComponent<Health>();
    }

    void OnGUI()
    {
        if (health == null || Camera.main == null)
            return;

        Vector3 screen = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 1.2f);

        GUI.Box(
            new Rect(
                screen.x - 40,
                Screen.height - screen.y,
                80,
                22),
            health.GetCurrentHealth() + "/" + health.maxHealth
        );
    }
    
}