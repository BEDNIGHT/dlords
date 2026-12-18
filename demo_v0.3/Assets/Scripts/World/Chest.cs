using UnityEngine;
using System.Collections.Generic;

public class Chest : MonoBehaviour
{
    [Header("Предмет")]
    public List<ItemData> rewards;

    private bool playerNear;

    private bool opened;

    private Inventory playerInventory;

    void Update()
    {
        if (!playerNear || opened)
            return;

        if (Input.GetKeyDown(KeyCode.E))
            OpenChest();
    }

    void OpenChest()
    {
        opened = true;

        if (rewards != null)
        {
            foreach (ItemData reward in rewards)
            {
                if (reward == null)
                    continue;

                WorldItemSpawner.Instance.Spawn(
                    new ItemInstance(reward),
                    transform.position);
            }
        }

        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        if (sr != null)
            sr.color = Color.gray;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.chestOpened = true;
            GameManager.Instance.CheckWin();
        }

        Debug.Log("Сундук открыт");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerNear = true;

        playerInventory = other.GetComponent<Inventory>();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerNear = false;

        playerInventory = null;
    }
}