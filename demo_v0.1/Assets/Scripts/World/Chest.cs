using UnityEngine;

public class Chest : MonoBehaviour
{
    [Header("Предмет в сундуке")]
    public ItemData reward;

    private bool playerNear;
    private bool opened;

    void Update()
    {
        if (!playerNear || opened)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            OpenChest();
        }
    }

    void OpenChest()
    {
        opened = true;

        if (reward != null)
        {
            ItemInstance item = Inventory.Instance.AddItem(reward);

            // Если нашли оружие — автоматически экипируем
            if (reward is WeaponData)
            {
                Equipment.Instance.mainWeapon = item;

                Debug.Log("Экипировано: " + reward.itemName);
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
        if (other.CompareTag("Player"))
            playerNear = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerNear = false;
    }
}