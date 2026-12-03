using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

//---------------------------------Dialogue inputs----------------------------------//
[System.Serializable]
public class DialogueCharacter
{
    public string name;
    public Sprite icon;
}

[System.Serializable]
public class DialogueLine
{
    public DialogueCharacter character = new DialogueCharacter();
    [TextArea(3, 10)]
    public string line;
    public AudioClip voiceClip;
}

[System.Serializable]
public class Dialogue
{
    public List<DialogueLine> dialogueLines = new List<DialogueLine>(); //an ordered list of lines
}

[System.Serializable]
public class DialogueChoice
{
    public string label;
    public Dialogue response = new Dialogue();
    public bool repeatable;

    [System.NonSerialized] public bool chosen;
}

public enum AdvanceMode //what makes the NPC move to the next state
{
    Manual,
    AfterOneTimeDialogue,
    AfterAllChoices
}

[System.Serializable]
public class DialogueState //one element in the States list
{
    public string stateName;
    public Dialogue oneTimeDialogue = new Dialogue();
    public bool repeatDialogue;
    public List<DialogueChoice> choices = new List<DialogueChoice>();
    public AdvanceMode advance;

    [System.NonSerialized] public bool hasPlayedDialogue;
}

public class DialogueTrigger : MonoBehaviour
{
    public Key interactKey = Key.E;
    public GameObject promptUI;
    public string playerTag = "Player";

    [Header("Dialogue states")]
    public int startState = 0;
    public List<DialogueState> states = new List<DialogueState>();

    private int state;
    private bool playerInRange = false;

    private void Awake()
    {
        state = startState;
    }

    private void Start()
    {
        if (promptUI != null) promptUI.SetActive(false); //hides press e
    }

    private void Update()
    {
        //Does the manager exist and is dia active
        bool dialogueOpen = DialogueManager.Instance != null
                            && DialogueManager.Instance.isDialogueActive; 

        if (promptUI != null)
            promptUI.SetActive(playerInRange && !dialogueOpen); //shows press e when in range and no dia

        if (playerInRange //start dialogue if: in range, nothing open, keyboard exists, E pressed
            && !dialogueOpen
            && Keyboard.current != null
            && Keyboard.current[interactKey].wasPressedThisFrame)
        {
            Interact();
        }
    }
   
    private void Interact() 
    {
        //go to the state - play the dialogue if has lines & hasnt played yet or repeated is ticked
        if (state < 0 || state >= states.Count) return;// stops if state number is not in my list
        DialogueState s = states[state];
        bool playDialogue = HasLines(s.oneTimeDialogue) && (!s.hasPlayedDialogue || s.repeatDialogue);

        if (playDialogue)
        {
            s.hasPlayedDialogue = true;
            DialogueManager.Instance.StartDialogue(s.oneTimeDialogue, () => AfterDialogue(s)); //when lines finish, run " after dialogue"
        }
        else if (HasChoicesLeft(s))
        {
            ShowChoices(s);
        }
    }
//-------------------------------------------ONE TIME DIALOGUE-----------------------------------//
    private void AfterDialogue(DialogueState s)
    {
        if (s.advance == AdvanceMode.AfterOneTimeDialogue)
        {
            NextState(); 
            return;
        }

        if (HasChoicesLeft(s)) ShowChoices(s);
    }
    //-------------------------------------------CHOICES-----------------------------------//
    private void ShowChoices(DialogueState s)
    {
        List<DialogueChoice> remaining = new List<DialogueChoice>(); //hold choice objects
        List<string> labels = new List<string>(); //hold button text

        foreach (DialogueChoice c in s.choices) 
        {
            if (c.chosen) continue; //if was already chosen, skip
            remaining.Add(c);
            labels.Add(c.label);
        }

        if (remaining.Count == 0) return;

        DialogueManager.Instance.ShowChoices(labels, i => OnChoicePicked(s, remaining[i])); // used Claude. When button i is pressed, find the matching choice
    }

    private void OnChoicePicked(DialogueState s, DialogueChoice c) 
    {
        if (!c.repeatable) c.chosen = true;//if not repeatable, its used
        DialogueManager.Instance.StartDialogue(c.response, () => AfterChoice(s));
    }

    private void AfterChoice(DialogueState s)
    {
        if (HasChoicesLeft(s, true))
        {
            ShowChoices(s);
            return;
        }

        if (s.advance == AdvanceMode.AfterAllChoices) NextState();
    }

    private bool HasChoicesLeft(DialogueState s, bool oneTimeOnly = false)
    {
        //true if any unused choice remains; with oneTimeOnly, repeatable ones are ignored
        foreach (DialogueChoice c in s.choices)
            if (!c.chosen && !(oneTimeOnly && c.repeatable)) return true;
        return false;
    }
    //------------------------------------HELPERS-------------------------------------//
    private bool HasLines(Dialogue d)
    {
        return d != null && d.dialogueLines.Count > 0;
    }
    //------------------------------------CHANGING STATE (called by other scripts)----//
    public void NextState() { state++; } //adds one
    public void SetState(int index) { state = index; } //jumps to number

    //-------------------------------------TRIGGER DETECTION---------------------------------//
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag)) playerInRange = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag)) playerInRange = false;
    }
}