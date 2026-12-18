using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG/Dialogue/Node")]
public class DialogueNode : ScriptableObject
{
    [Header("Текст")]
    [TextArea(5, 10)]
    public string text;

    [Header("Ответы")]
    public List<DialogueChoice> choices = new();

    [Header("Действия при открытии")]
    public DialogueAction[] onEnterActions;
}