using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Inventory inventory = other.GetComponent<Inventory>();

        if (inventory == null)
            return;

        WorldItem worldItem = GetComponent<WorldItem>();

        if (worldItem == null)
            return;

        inventory.AddItem(worldItem.Item);

        Destroy(gameObject);
    }
}