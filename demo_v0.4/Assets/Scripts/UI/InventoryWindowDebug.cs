using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Inventory))]
[RequireComponent(typeof(Equipment))]
public class InventoryWindowDebug : MonoBehaviour
{
    private Inventory inventory;
    private Equipment equipment;

    private bool opened;

    private int selectedIndex;

    private InventoryFilter currentFilter = InventoryFilter.All;

    private readonly List<ItemInstance> visibleItems = new();

    private void Awake()
    {
        inventory = GetComponent<Inventory>();
        equipment = GetComponent<Equipment>();
    }

    private void Update()
    {
        if (GameInput.Instance.InventoryPressed)
        {
            opened = !opened;

            if (opened)
                RefreshVisibleItems();

            return;
        }

        if (!opened)
            return;

        HandleInput();
        if (GameInput.Instance.UISubmit)
        {
            UseSelectedItem();
        }
    }

        void UseSelectedItem()
    {
        if (selectedIndex < 0 || selectedIndex >= visibleItems.Count)
            return;

        ItemInstance item = visibleItems[selectedIndex];

        // Всё, что имеет слот экипировки
        if (item.data.slot != EquipmentSlot.None)
        {
            ToggleEquip(item);
            RefreshVisibleItems();
            return;
        }

        switch (item.data.itemType)
        {
            case ItemType.Potion:
                UsePotion(item);
                break;

            case ItemType.Document:
                ReadDocument(item);
                break;

            case ItemType.ArcaneSpell:
                Debug.Log("Арканическая магия пока не реализована.");
                break;

            case ItemType.InferiorSpell:
                Debug.Log("Низшая магия пока не реализована.");
                break;

            case ItemType.CelestialCrystal:
                Debug.Log("Небесная магия пока не реализована.");
                break;

            case ItemType.RuneStone:
                Debug.Log("Рунная магия пока не реализована.");
                break;

            default:
                Debug.Log(item.DisplayName + " пока ничего не делает.");
                break;
        }

        RefreshVisibleItems();
    }

    void ToggleEquip(ItemInstance item)
    {
        if (item.equipped)
        {
            equipment.Unequip(item.data.slot);

            Debug.Log("Снят: " + item.DisplayName);
        }
        else
        {
            equipment.Equip(item);

            Debug.Log("Надет: " + item.DisplayName);
        }
    }

        void ReadDocument(ItemInstance item)
    {
        Debug.Log("Открыт документ: " + item.DisplayName);
    }

        void UsePotion(ItemInstance item)
    {
        Debug.Log("Использовано: " + item.DisplayName);

        item.amount--;

        if (item.amount <= 0)
            inventory.RemoveItem(item);
    }

        void ReadBook(ItemInstance item)
    {
        Debug.Log("Прочитана книга: " + item.DisplayName);
    }

    void HandleInput()
    {
        if (GameInput.Instance.UISecondClick)
        {
            DropSelectedItem();
        }
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            selectedIndex--;

            if (selectedIndex < 0)
                selectedIndex = 0;
        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            selectedIndex++;

            if (selectedIndex >= visibleItems.Count)
                selectedIndex = visibleItems.Count - 1;
        }

        HandleFilters();
    }

    void HandleFilters()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            SetFilter(InventoryFilter.All);

        if (Input.GetKeyDown(KeyCode.Alpha2))
            SetFilter(InventoryFilter.Equipment);

        if (Input.GetKeyDown(KeyCode.Alpha3))
            SetFilter(InventoryFilter.Keys);

        if (Input.GetKeyDown(KeyCode.Alpha4))
            SetFilter(InventoryFilter.Letters);

        if (Input.GetKeyDown(KeyCode.Alpha5))
            SetFilter(InventoryFilter.Junk);

        if (Input.GetKeyDown(KeyCode.Alpha6))
            SetFilter(InventoryFilter.Arcane);

        if (Input.GetKeyDown(KeyCode.Alpha7))
            SetFilter(InventoryFilter.Celestial);

        if (Input.GetKeyDown(KeyCode.Alpha8))
            SetFilter(InventoryFilter.Inferior);

        if (Input.GetKeyDown(KeyCode.Alpha9))
            SetFilter(InventoryFilter.Rune);

        if (Input.GetKeyDown(KeyCode.Alpha0))
            SetFilter(InventoryFilter.Potion);
    }

        void DropSelectedItem()
    {
        if (selectedIndex < 0 || selectedIndex >= visibleItems.Count)
            return;

        ItemInstance item = visibleItems[selectedIndex];

        if (!item.CanPerform(ItemAction.Drop))
        {
            Debug.Log("Этот предмет нельзя выбросить.");
            return;
        }

        if (item.equipped)
            equipment.Unequip(item.data.slot);

        inventory.RemoveItem(item);

        WorldItemSpawner.Instance.Spawn(
            item,
            transform.position);

        RefreshVisibleItems();

        if (selectedIndex >= visibleItems.Count)
            selectedIndex = Mathf.Max(0, visibleItems.Count - 1);
    }

    void SetFilter(InventoryFilter filter)
    {
        currentFilter = filter;

        selectedIndex = 0;

        RefreshVisibleItems();
    }

    void RefreshVisibleItems()
    {
        visibleItems.Clear();

        foreach (ItemInstance item in inventory.Items)
        {
            if (currentFilter == InventoryFilter.All)
            {
                visibleItems.Add(item);
                continue;
            }

            if (item.data.inventoryFilter == currentFilter)
                visibleItems.Add(item);
        }
    }

    private void OnGUI()
    {
        if (!opened)
            return;

        DrawEquipment();

        DrawItemInfo();

        DrawInventory();

        DrawFooter();
    }
    
        void DrawItemInfo()
    {
        if (selectedIndex < 0 || selectedIndex >= visibleItems.Count)
            return;

        ItemInstance item = visibleItems[selectedIndex];

        GUILayout.BeginArea(
            new Rect(820, 20, 280, 420),
            "Информация",
            GUI.skin.window);

        GUILayout.Label(item.DisplayName);

        GUILayout.Space(10);

        GUILayout.Label("Тип: " + item.data.itemType);

        if (item.identified)
        {
            if (item.data.useDurability)
                GUILayout.Label("Прочность: " + item.durability + "/" + item.data.maxDurability);

            if (item.amount > 1)
                GUILayout.Label("Количество: " + item.amount);

            //GUILayout.Label("Цена: " + item.data.value);
        }

        GUILayout.Space(15);

        GUILayout.Label(item.DisplayDescription);

        GUILayout.EndArea();
    }

    void DrawEquipment()
    {
        GUILayout.BeginArea(
            new Rect(20,20,260,420),
            "Экипировка",
            GUI.skin.window);

        DrawSlot("Шлем", EquipmentSlot.Helmet);
        DrawSlot("Броня", EquipmentSlot.Chest);
        DrawSlot("Перчатки", EquipmentSlot.Gloves);
        DrawSlot("Поножи", EquipmentSlot.Pants);
        DrawSlot("Ботинки", EquipmentSlot.Boots);

        GUILayout.Space(10);

        DrawSlot("Пояс", EquipmentSlot.Belt);
        DrawSlot("Амулет", EquipmentSlot.Necklace);
        DrawSlot("Кольцо 1", EquipmentSlot.Ring1);
        DrawSlot("Кольцо 2", EquipmentSlot.Ring2);

        GUILayout.Space(10);

        DrawSlot("Оружие", EquipmentSlot.MainWeapon);
        DrawSlot("Щит", EquipmentSlot.OffHand);

        GUILayout.EndArea();
    }

    void DrawSlot(string title, EquipmentSlot slot)
    {
        ItemInstance item = equipment.GetItem(slot);

        GUILayout.Label(
            title + ": " +
            (item == null ? "-" : item.DisplayName));
    }

    void DrawInventory()
    {
        GUILayout.BeginArea(
            new Rect(300,20,500,420),
            "Инвентарь",
            GUI.skin.window);

        GUILayout.Label("Фильтр: " + currentFilter);

        GUILayout.Space(10);

        for(int i=0;i<visibleItems.Count;i++)
        {
            ItemInstance item = visibleItems[i];

            string text = "";

            if(i==selectedIndex)
                text+="> ";

            text+=item.DisplayName;

            if(item.equipped)
                text+=" [Н]";

            if(item.data.isQuestItem)
                text+=" [К]";

            if(!item.identified)
                text+=" [?]";

            if(item.amount>1)
                text+=" x"+item.amount;

            if(item.data.useDurability)
                text+=" "+item.durability+"/"+item.data.maxDurability;

            GUILayout.Label(text);
        }

        GUILayout.EndArea();
    }

    void DrawFooter()
    {
        GUILayout.BeginArea(
            new Rect(20,450,780,160),
            GUI.skin.box);

        GUILayout.Label("Золото: "+inventory.Gold);

        GUILayout.Space(10);

        GUILayout.Label("1 Все                      6 Аркан             ↑ ↓ - выбрать предмет");
        GUILayout.Label("2 Экипировка       7 Небесная          Enter - использовать");
        GUILayout.Label("3 Ключи                8 Низшая            Delete - выбросить");
        GUILayout.Label("4 Письма               9 Руны");
        GUILayout.Label("5 Мусор                0 Зелья");

        GUILayout.EndArea();
    }
}