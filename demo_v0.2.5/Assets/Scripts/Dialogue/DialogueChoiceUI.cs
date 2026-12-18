using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class DialogueChoiceUI : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerClickHandler
{
    [SerializeField] private TMP_Text text;

    private DialogueChoice choice;

    private bool closeDialogue;

    public void Init(DialogueChoice newChoice)
    {
        choice = newChoice;

        closeDialogue = false;

        text.text = newChoice.text;
        text.color = Color.white;
    }

    public void InitClose()
    {
        choice = null;

        closeDialogue = true;

        text.text = "Закрыть";
        text.color = Color.white;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        text.color = new Color(1f, 0.75f, 0.2f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        text.color = Color.white;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (closeDialogue)
        {
            DialogueManager.Instance.CloseDialogue();
            return;
        }

        DialogueManager.Instance.SelectChoice(choice);
    }
}