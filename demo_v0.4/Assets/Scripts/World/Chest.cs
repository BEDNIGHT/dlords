using UnityEngine;
using System.Collections.Generic;

public class Chest : Interactable
{
    [Header("Предметы")]
    public List<ItemData> rewards;

    private bool opened;

    public override void Interact(Character interactor)
    {
        if (opened)
            return;

        OpenChest();
    }

    private void OpenChest()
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
                    transform.position,
                    transform.right);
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
}