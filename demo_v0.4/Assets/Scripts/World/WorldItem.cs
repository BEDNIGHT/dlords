using UnityEngine;

public class WorldItem : Interactable
{
    [SerializeField]
    private ItemInstance item;

    [SerializeField]
    private SpriteRenderer spriteRenderer;

    public ItemInstance Item => item;

    private void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    public void Initialize(ItemInstance instance)
    {
        item = instance;

        if (item == null)
            return;

        if (spriteRenderer != null)
            spriteRenderer.sprite = item.data.icon;

        gameObject.name = item.data.itemName;
    }

    public override void Interact(Character interactor)
    {
        Inventory inventory = interactor.GetComponent<Inventory>();

        if (inventory == null)
            return;

        inventory.AddItem(item);

        Destroy(gameObject);
    }
}