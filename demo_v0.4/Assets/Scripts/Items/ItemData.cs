using UnityEngine;

public abstract class ItemData : ScriptableObject
{
    [Header("Основное")]
    public string itemID;

    public string itemName;

    [TextArea]
    public string description;

    public Sprite icon;

    [Header("Тип")]
    public ItemType itemType;

    [Header("Стоимость")]
    public int price;

    [Header("Квест")]
    public bool isQuestItem;

    [Header("Инвентарь")]

    // Можно складывать в один слот
    public bool stackable;

    // Максимальный размер стака
    public int maxStack = 1;

    // Можно ли разделять стак
    public bool splitStack = true;

    public InventoryFilter inventoryFilter = InventoryFilter.All;

    [Header("Прочность")]

    // Есть ли прочность вообще
    public bool useDurability;

    // Максимальная прочность
    public int maxDurability = 100;

    [Header("Экипировка")]

    public EquipmentSlot slot;
}