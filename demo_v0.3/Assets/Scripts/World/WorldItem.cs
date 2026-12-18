using UnityEngine;

public class WorldItem : MonoBehaviour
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
    private void Start()
    {
        // Потом здесь будет анимация выпадения
    }
}