using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    private Dialogue currentDialogue;
    private DialogueNode currentNode;

    public bool IsOpen { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    public void StartDialogue(Dialogue dialogue)
    {
        if (dialogue == null)
            return;

        currentDialogue = dialogue;

        IsOpen = true;

        DialogueUI.Instance.ClearDialogueHistory();

        OpenNode(dialogue.startNode);
    }

    void OpenNode(DialogueNode node)
    {

        Debug.Log("Node = " + node);

        if (node == null)
        {
            Debug.LogError("Node == NULL");
            CloseDialogue();
            return;
        }

        currentNode = node;

        DialogueUI.Instance.Show();
        DialogueUI.Instance.SetSpeaker(node.speaker);
        DialogueUI.Instance.SetText(node.text);
        DialogueUI.Instance.AddNpcMessage(node.speaker, node.text);
        DialogueUI.Instance.ShowChoices(node.choices);
    }

    public void SelectChoice(DialogueChoice choice)
    {
        if (choice == null)
            return;
    DialogueUI.Instance.AddPlayerMessage(
        "Игрок",
        choice.text);
        OpenNode(choice.nextNode);
    }

    public void CloseDialogue()
    {
        IsOpen = false;

        currentDialogue = null;
        currentNode = null;

        DialogueUI.Instance.Hide();
    }
}