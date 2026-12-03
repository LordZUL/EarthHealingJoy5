using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    public Image characterIcon;
    public TextMeshProUGUI characterName;
    public TextMeshProUGUI dialogueArea;
    public Animator animator;

    public float typingSpeed = 0.03f;
    public bool isDialogueActive = false;

    private Queue<DialogueLine> lines;
    private DialogueLine currentLine;
    private bool isTyping = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        lines = new Queue<DialogueLine>();
    }

    private void Start()
    {
        PlayState("hide");
    }

    private void Update()
    {
        if (!isDialogueActive || Keyboard.current == null) return;

        if (Keyboard.current.enterKey.wasPressedThisFrame
            || Keyboard.current.numpadEnterKey.wasPressedThisFrame
            || Keyboard.current.zKey.wasPressedThisFrame)
        {
            DisplayNextDialogueLine();
        }
    }

    private void PlayState(string stateName)
    {
        if (animator == null) return;

        if (animator.HasState(0, Animator.StringToHash(stateName)))
            animator.Play(stateName);
        else
            Debug.LogWarning("Animator has no state named '" + stateName + "'");
    }

    public void StartDialogue(Dialogue dialogue)

    {
        Debug.Log("StartDialogue called");
       
        isDialogueActive = true;

        PlayState("Show");

        lines.Clear();
        foreach (DialogueLine dialogueLine in dialogue.dialogueLines)
        {
            lines.Enqueue(dialogueLine);
        }

        DisplayNextDialogueLine();
    }

    public void DisplayNextDialogueLine()
    {
        // If still typing, finish the line instantly instead of skipping it
        if (isTyping)
        {
            StopAllCoroutines();
            dialogueArea.text = currentLine.line;
            isTyping = false;
            return;
        }

        if (lines.Count == 0)
        {
            EndDialogue();
            return;
        }

        currentLine = lines.Dequeue();

        if (currentLine.character != null)
        {
            if (characterIcon != null) characterIcon.sprite = currentLine.character.icon;
            if (characterName != null) characterName.text = currentLine.character.name;
        }

        StopAllCoroutines();
        StartCoroutine(TypeSentence(currentLine));
    }

    private IEnumerator TypeSentence(DialogueLine dialogueLine)
    {
        isTyping = true;
        dialogueArea.text = "";

        foreach (char letter in dialogueLine.line.ToCharArray())
        {
            dialogueArea.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

    private void EndDialogue()
    {
        isDialogueActive = false;
        PlayState("Hide");
    }
}