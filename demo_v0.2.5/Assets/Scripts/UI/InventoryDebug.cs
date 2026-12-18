using UnityEngine;

public class InventoryDebug : MonoBehaviour
{
    bool opened = false;

    int selectedIndex = 0;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
            opened = !opened;

        if (!opened)
            return;

        if (Inventory.Instance.items.Count == 0)
            return;

        // Выбор предмета
        if (Input.GetKeyDown(KeyCode.Alpha1))
            selectedIndex = 0;

        if (Input.GetKeyDown(KeyCode.Alpha2))
            selectedIndex = 1;

        if (Input.GetKeyDown(KeyCode.Alpha3))
            selectedIndex = 2;

        if (selectedIndex >= Inventory.Instance.items.Count)
            selectedIndex = Inventory.Instance.items.Count - 1;

        ItemInstance item = Inventory.Instance.items[selectedIndex];

        // Надеть
        if (Input.GetKeyDown(KeyCode.E))
            Inventory.Instance.Equip(item);

        // Снять
        if (Input.GetKeyDown(KeyCode.R))
            Inventory.Instance.Unequip(item);
    }

    void OnGUI()
    {
        if (!opened)
            return;

        GUILayout.BeginArea(new Rect(10,140,350,350),"Inventory","Box");

        GUILayout.Label("I - закрыть");
        GUILayout.Space(10);

        for(int i=0;i<Inventory.Instance.items.Count;i++)
        {
            ItemInstance item = Inventory.Instance.items[i];

            string text = (i+1) + ". " + item.data.itemName;

            if(item.equipped)
                text += "  [НАДЕТО]";

            if(i==selectedIndex)
                text = "> " + text;

            GUILayout.Label(text);
        }

        GUILayout.Space(15);

        GUILayout.Label("1-3 - выбрать предмет");
        GUILayout.Label("E - экипировать");
        GUILayout.Label("R - снять оружие");

        GUILayout.EndArea();
    }
}