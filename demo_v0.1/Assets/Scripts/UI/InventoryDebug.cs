using UnityEngine;

public class InventoryDebug : MonoBehaviour
{
    bool opened = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
            opened = !opened;

        if (!opened)
            return;

        if (Inventory.Instance.items.Count == 0)
            return;

        ItemInstance item = Inventory.Instance.items[0];

        if (Input.GetKeyDown(KeyCode.E))
            Inventory.Instance.Equip(item);

        if (Input.GetKeyDown(KeyCode.R))
            Inventory.Instance.UnequipWeapon();
    }

    void OnGUI()
    {
        if (!opened)
            return;

        GUILayout.BeginArea(new Rect(20,20,300,300),"Inventory","Box");

        GUILayout.Label("I - закрыть");

        GUILayout.Space(15);

        foreach(ItemInstance item in Inventory.Instance.items)
        {
            string text = item.data.itemName;

            if(item.equipped)
                text += " (НАДЕТО)";

            GUILayout.Label(text);
        }

        GUILayout.Space(15);

        GUILayout.Label("E - Надеть первый предмет");

        GUILayout.Label("R - Снять оружие");

        GUILayout.EndArea();
    }
}