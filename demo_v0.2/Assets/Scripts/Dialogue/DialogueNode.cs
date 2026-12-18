using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG/Dialogue Node")]
public class DialogueNode : ScriptableObject
{
    [Header("NPC")]

    public string speaker;

    [TextArea(5,10)]
    public string text;

    [Header("Ответы")]

    public List<DialogueChoice> choices = new();
}