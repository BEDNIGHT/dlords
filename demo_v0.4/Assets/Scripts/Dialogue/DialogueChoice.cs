using System;
using UnityEngine;

[Serializable]
public class DialogueChoice
{
    [Header("Текст")]
    [TextArea]
    public string text;

    [Header("Следующий узел")]
    public DialogueNode nextNode;

    [Header("Условия")]
    public DialogueCondition[] conditions;

    [Header("Действия")]
    public DialogueAction[] actions;
}