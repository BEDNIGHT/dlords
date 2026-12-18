using UnityEngine;

public class ItemData : ScriptableObject
{
    [Header("Основное")]

    public string itemName;

    [TextArea]
    public string description;

    public Sprite icon;

    public ItemType itemType;

    public EquipmentSlot slot;

    [Header("Экономика")]

    public int value = 10;

    public int weight = 1;

    public bool stackable = false;

    public int maxStack = 1;
}