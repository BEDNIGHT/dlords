using UnityEngine;

[RequireComponent(typeof(Character))]
public class NPC : MonoBehaviour
{
    [Header("Диалог")]
    [SerializeField] private Dialogue dialogue;

    private Character character;
    private PlayerCharacter playerNear;

    private void Awake()
    {
        character = GetComponent<Character>();
    }

    private void Update()
    {
        if (playerNear == null)
            return;

        if (GameInput.Instance.InteractPressed)
        {
            if (!DialogueManager.Instance.IsOpen)
            {
                DialogueManager.Instance.StartDialogue(
                    playerNear.Character,
                    character,
                    dialogue);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerCharacter player = other.GetComponent<PlayerCharacter>();

        if (player != null)
            playerNear = player;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        PlayerCharacter player = other.GetComponent<PlayerCharacter>();

        if (player == playerNear)
        {
            playerNear = null;

            if (DialogueManager.Instance.IsOpen)
                DialogueManager.Instance.CloseDialogue();
        }
    }
}