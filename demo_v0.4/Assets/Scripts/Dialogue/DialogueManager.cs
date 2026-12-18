using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    private Dialogue currentDialogue;
    private DialogueNode currentNode;

    // Кто начал разговор
    private Character initiator;

    // С кем разговаривают
    private Character target;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void StartDialogue(
        Character initiator,
        Character target,
        Dialogue dialogue)
    {
        if (dialogue == null)
            return;

        if (initiator == null)
            return;

        if (target == null)
            return;

        this.initiator = initiator;
        this.target = target;

        currentDialogue = dialogue;

        IsOpen = true;

        DialogueUI.Instance.ClearDialogueHistory();

        OpenNode(dialogue.startNode);
    }

    private void OpenNode(DialogueNode node)
    {
        if (node == null)
        {
            CloseDialogue();
            return;
        }

        currentNode = node;

        DialogueUI.Instance.Show();

        // Имя NPC берётся не из диалога, а из самого персонажа
        DialogueUI.Instance.AddNpcMessage(
            target.CharacterName,
            node.text);

        DialogueUI.Instance.ShowChoices(node.choices);
    }

    public void SelectChoice(DialogueChoice choice)
    {
        if (choice == null)
            return;

        DialogueUI.Instance.AddPlayerMessage(
            initiator.CharacterName,
            choice.text);

        if (choice.nextNode == null)
        {
            CloseDialogue();
            return;
        }

        OpenNode(choice.nextNode);
    }

    public void CloseDialogue()
    {
        IsOpen = false;

        currentDialogue = null;
        currentNode = null;

        initiator = null;
        target = null;

        DialogueUI.Instance.Hide();
    }

    public Character GetInitiator()
    {
        return initiator;
    }

    public Character GetTarget()
    {
        return target;
    }
}