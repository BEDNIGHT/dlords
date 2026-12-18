using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG/Loot Table")]
public class LootTable : ScriptableObject
{
    public List<LootEntry> loot = new();
}