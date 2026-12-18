using TMPro;
using UnityEngine;

public class DialogueMessageUI : MonoBehaviour
{
    [SerializeField] private TMP_Text speakerText;
    [SerializeField] private TMP_Text messageText;

    public void Init(string speaker, string message)
    {
        speakerText.text = speaker;
        messageText.text = message;
    }
}