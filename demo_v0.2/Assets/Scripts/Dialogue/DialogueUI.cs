using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance;

    [Header("UI")]
    public GameObject dialogueWindow;
    public GameObject choiceWindow;

    public TMP_Text speakerText;
    public TMP_Text dialogueText;

    [Header("Ответы")]
    public Transform choicesParent;

    public DialogueChoiceUI choicePrefab;

    private readonly List<DialogueChoiceUI> choicesUI = new();

    void Awake()
    {
    
        Instance = this;

        dialogueWindow.SetActive(false);
        choiceWindow.SetActive(false);
    }

    public void Show()
    {
        dialogueWindow.SetActive(true);
        choiceWindow.SetActive(true);
    }

    public void Hide()
    {
        dialogueWindow.SetActive(false);
        choiceWindow.SetActive(false);

        ClearChoices();
    }

    public void SetSpeaker(string speaker)
    {
        speakerText.text = speaker;
    }

    public void SetText(string text)
    {
        dialogueText.text = text;
    }

    public void ShowChoices(List<DialogueChoice> choices)
    {
        ClearChoices();

        if (choices == null || choices.Count == 0)
        {
            DialogueChoiceUI item = Instantiate(choicePrefab, choicesParent);

            choicesUI.Add(item);

            item.InitClose();

            return;
        }

        foreach (DialogueChoice choice in choices)
        {
            DialogueChoiceUI item = Instantiate(choicePrefab, choicesParent);

            choicesUI.Add(item);

            item.Init(choice);
        }
    }

    void ClearChoices()
    {
        foreach (DialogueChoiceUI item in choicesUI)
        {
            Destroy(item.gameObject);
        }

        choicesUI.Clear();
    }
}