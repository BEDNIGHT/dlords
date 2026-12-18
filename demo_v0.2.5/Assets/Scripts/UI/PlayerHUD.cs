using UnityEngine;

public class PlayerHUD : MonoBehaviour
{
    private Health health;
    private PlayerStats playerStats;

    void Start()
    {
        health = GetComponent<Health>();
        playerStats = GetComponent<PlayerStats>();
    }

    void OnGUI()
    {
        if (health == null)
            return;

        GUILayout.BeginArea(new Rect(10, 10, 220, 120), "Player", "Box");

        GUILayout.Label("HP: " + health.GetCurrentHealth() + " / " + health.maxHealth);

        if (playerStats != null)
        {
            GUILayout.Label("LVL: " + playerStats.level);
            GUILayout.Label("XP: " + playerStats.experience + " / " + playerStats.experienceToNextLevel);
        }

        GUILayout.EndArea();
    }
}