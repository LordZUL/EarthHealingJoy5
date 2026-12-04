using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    public PlayerController playerController;
    public TextMeshProUGUI hintText;
    public string continueHint = "Press Enter or Z to continue...";
    public string choiceHint = "Use mouse or number keys (1 or 2) to make a choice.";

    public Image characterIcon;
    public TextMeshProUGUI characterName;
    public TextMeshProUGUI dialogueArea;
    public Animator animator;
    public string unseenState = "Unseen";
    public string showState = "Show";
    public string hideState = "Hide";
    public Button[] choiceButtons;

    public AudioSource voiceSource;
    public float typingSpeed = 0.03f;
    public bool isDialogueActive { get; private set; }// need to know if convo open but check box is not needed

    private Queue<DialogueLine> lines;
    private DialogueLine currentLine;
    private bool isTyping = false;
    private bool boxShown = false;
    private bool choosing = false;
    private int visibleChoices = 0;
    private System.Action onFinished;
    private System.Action<int> onChoicePicked;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        lines = new Queue<DialogueLine>();
        HideChoices();
    }

    private void Start()
    {
        PlayState(unseenState);//animation state where nothing happens
    }

    private void Update()
    {
        playerController.enabled = !(isDialogueActive || choosing);

        if (!isDialogueActive || Keyboard.current == null) return;

        if (choosing) //keys for choosing
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame) PickChoice(0);
            else if (Keyboard.current.digit2Key.wasPressedThisFrame) PickChoice(1);
            return;
        }
        //keys for con't the dia
        if (Keyboard.current.zKey.wasPressedThisFrame
            || Keyboard.current.enterKey.wasPressedThisFrame
            || Keyboard.current.numpadEnterKey.wasPressedThisFrame
            || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame))
        {
            DisplayNextDialogueLine();
        }
    }

    private void PlayState(string stateName) //playing animation
    {
        if (animator == null) return;

        if (animator.HasState(0, Animator.StringToHash(stateName))) //Used Claude
            animator.Play(stateName);    
    }

    private void ShowBox()
    {
        if (boxShown) return;
        PlayState(showState);
        boxShown = true;
    }

    private void HideBox()
    {
        if (!boxShown) return;
        PlayState(hideState);
        boxShown = false;
    }

    private void CloseBox()
    {
        HideBox();
        HideChoices();
        isDialogueActive = false;
        StopVoice();
    }

    private void StopVoice()
    {
        if (voiceSource != null) voiceSource.Stop();
    }

    private void PlayVoice(AudioClip clip) //stops voice, quits if no clip, otherwise set clip and play
    {
        StopVoice();
        if (clip == null || voiceSource == null) return;
        voiceSource.clip = clip;
        voiceSource.Play();
    }

    private void SetHint(string message)//bottom text hint text
    {
        if (hintText != null) hintText.text = message;
    }

    public void StartDialogue(Dialogue dialogue, System.Action finished = null)// 
    {
        
        SetHint(continueHint);
        isDialogueActive = true;
        onFinished = finished;
        HideChoices();
        ShowBox();

        lines.Clear();//empty queue
        foreach (DialogueLine dialogueLine in dialogue.dialogueLines)
        {
            lines.Enqueue(dialogueLine);//add every line in order
        }

        DisplayNextDialogueLine();//show first dialogue line
    }

    public void DisplayNextDialogueLine()
    {
        if (!isDialogueActive || choosing) return; //ignores pressingnothing open or buttons

        if (isTyping)
        {
            // if letters are still appearing, skip to full line.
            StopAllCoroutines();
            dialogueArea.text = currentLine.line;
            dialogueArea.maxVisibleCharacters = int.MaxValue;
            isTyping = false;
            return;
        }

        if (lines.Count == 0)
        {
            EndDialogue();
            return;
        }//no lines, convo over

        currentLine = lines.Dequeue(); //Takes next line off
        ApplyCharacter(currentLine.character); //set name and img
        PlayVoice(currentLine.voiceClip);//audio

        StopAllCoroutines(); //cancel other typing
        StartCoroutine(TypeSentence(currentLine)); //start new type
    }

    private void ApplyCharacter(DialogueCharacter c)
    {
        //needs name and img
        bool hasCharacter = c != null && (!string.IsNullOrEmpty(c.name) || c.icon != null);

        if (characterName != null)
            characterName.text = hasCharacter ? c.name : "";

        if (characterIcon != null)
        {
            bool hasIcon = hasCharacter && c.icon != null;
            characterIcon.sprite = hasIcon ? c.icon : null;
            characterIcon.enabled = hasIcon;
        }
    }
    //------------------------------TYPING EFFECT-------------------------------------------//
    private IEnumerator TypeSentence(DialogueLine dialogueLine)
    {
        isTyping = true;

        dialogueArea.text = dialogueLine.line;
        dialogueArea.maxVisibleCharacters = 0;
        dialogueArea.ForceMeshUpdate();

        int total = dialogueArea.textInfo.characterCount;
        WaitForSecondsRealtime wait = new WaitForSecondsRealtime(typingSpeed);

        for (int i = 1; i <= total; i++)
        {
            dialogueArea.maxVisibleCharacters = i;
            yield return wait;
        }

        dialogueArea.maxVisibleCharacters = int.MaxValue;
        isTyping = false;
    }

    private void EndDialogue()
    {
        StopVoice();

        System.Action callback = onFinished;
        onFinished = null;
        isDialogueActive = false;
        if (callback != null) callback();
        if (!isDialogueActive) CloseBox();
       
    }

    public void ShowChoices(List<string> labels, System.Action<int> picked)
    {
        //Switches into choice mode and clears the text area.
        if (choiceButtons == null || choiceButtons.Length == 0) return;
        SetHint(choiceHint);

        isDialogueActive = true;
        choosing = true;
        onChoicePicked = picked;

        ShowBox();
        StopAllCoroutines();
        StopVoice();
        isTyping = false;
        dialogueArea.text = "";
        dialogueArea.maxVisibleCharacters = int.MaxValue;
        ApplyCharacter(null);

        visibleChoices = Mathf.Min(labels.Count, choiceButtons.Length);
        //Shows amount of choices, but never more buttons than you have

        for (int i = 0; i < choiceButtons.Length; i++)
        {
            bool on = i < visibleChoices;
            choiceButtons[i].gameObject.SetActive(on);//show or hid button
            if (!on) continue;

            TextMeshProUGUI label = choiceButtons[i].GetComponentInChildren<TextMeshProUGUI>();
            if (label != null) label.text = (i + 1) + ". " + labels[i];

            int index = i;
            choiceButtons[i].onClick.RemoveAllListeners();//clear old clikc actions
            choiceButtons[i].onClick.AddListener(() => PickChoice(index));//new click
        }
    }

    private void PickChoice(int index)
    {
        if (!choosing || index >= visibleChoices) return;

        choosing = false;
        HideChoices();

        System.Action<int> callback = onChoicePicked;
        onChoicePicked = null;
        if (callback != null) callback(index);
    }

    private void HideChoices()
    {
        if (choiceButtons == null) return;
        foreach (Button b in choiceButtons)
            if (b != null) b.gameObject.SetActive(false);
    }
}