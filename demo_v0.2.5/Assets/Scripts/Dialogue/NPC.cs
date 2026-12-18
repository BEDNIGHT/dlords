using UnityEngine;

public class NPC : MonoBehaviour
{
    [Header("Диалог")]
    public Dialogue dialogue;

    private bool playerNear;

    void Update()
    {
        if (!playerNear)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (!DialogueManager.Instance.IsOpen)
            {
                DialogueManager.Instance.StartDialogue(dialogue);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerNear = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerNear = false;

        if (DialogueManager.Instance.IsOpen)
            DialogueManager.Instance.CloseDialogue();
    }
}