using System;

[Serializable]
public class ItemInstance
{
    public ItemData data;

    public int amount = 1;

    public int durability = 100;

    public bool equipped = false;
}