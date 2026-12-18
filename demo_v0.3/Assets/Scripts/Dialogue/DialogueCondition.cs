using UnityEngine;

public abstract class DialogueCondition : ScriptableObject
{
    public abstract bool IsMet(Character initiator, Character target);
}