using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject winPanel;

    public bool goblinDead = false;
    public bool chestOpened = false;

    void Awake()
    {
        Instance = this;
    }

    public void CheckWin()
    {
        if (goblinDead && chestOpened)
        {
            if (winPanel != null)
            {
                winPanel.SetActive(true);
                Time.timeScale = 0;
            }

            Debug.Log("========================");
            Debug.Log("ДЕМО ПРОЙДЕНО!");
            Debug.Log("========================");
        }
    }
}