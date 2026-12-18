using System;
using UnityEngine;

[Serializable]
public class DialogueChoice
{
    [TextArea]
    public string text;

    public DialogueNode nextNode;
}