using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Manager_Dialog : MonoBehaviour
{
    public static Manager_Dialog Instance;

    [Header("------SENTENCES OF DIALOGUE------")]
    public List<string> Sentences;
    public bool startedDialog;

    [Header("------HUD COMPONENTS------")]
    public Image _dialoguePanel;
    public TextMeshProUGUI _nameText;
    public TextMeshProUGUI _dialogueText;

    private void Awake()
    {
        Instance = this;

    }

    private void Update()
    {
        if (startedDialog)
        {
            if (Manager_Input.Instance.input.Player.Interact.WasPressedThisFrame())
            {
                NextSentence();
            }
        }
    }    

    public void StartDialogue(DialogueClass dialog)
    {
        // SET INPUT
        Manager_Input.Instance.SetInputToPause(false);
        
        startedDialog = true;

        // SET UI
        _dialoguePanel.gameObject.SetActive(true);
        _nameText.text = dialog.name;

        // RESET SENTENCES
        Sentences.Clear();

        foreach (string phrase in dialog.phrases)
        {
            Sentences.Add(phrase);
        }

        NextSentence();
    }

    public void NextSentence()
    {
        if (Sentences.Count > 0) 
        {
            Debug.Log("NEXT");

            string sentence = Sentences[0];
            _dialogueText.text = sentence;
            Sentences.RemoveAt(0);

        }
        else 
        {
            EndDialogue();
        }

    }

    public void EndDialogue()
    {
        _dialoguePanel.gameObject.SetActive(false);
        Manager_Input.Instance.SetInputToPause(true);

        startedDialog = false;
    }
        


}
