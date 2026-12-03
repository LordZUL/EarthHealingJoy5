using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public class DialogueCharacter
{
    public string name;
    public Sprite icon;
}

[System.Serializable]
public class DialogueLine
{
    public DialogueCharacter character;
    [TextArea(3, 10)]
    public string line;
    public AudioClip voiceClip;
}

[System.Serializable]
public class Dialogue
{
    public List<DialogueLine> dialogueLines = new List<DialogueLine>();
}

public class DialogueTrigger : MonoBehaviour
{
    public Dialogue dialogue;
    public Key interactKey = Key.E;
    public GameObject promptUI;
    public string playerTag = "Player";

    private bool playerInRange = false;

    private void Start()
    {
        if (promptUI != null) promptUI.SetActive(false);
    }

    private void Update()
    {
        bool dialogueOpen = DialogueManager.Instance != null
                            && DialogueManager.Instance.isDialogueActive;

        // Show the prompt only while in range and not talking
        if (promptUI != null)
            promptUI.SetActive(playerInRange && !dialogueOpen);

        // Press E to start the dialogue
        if (playerInRange
            && !dialogueOpen
            && Keyboard.current != null
            && Keyboard.current[interactKey].wasPressedThisFrame)
        {
            if (DialogueManager.Instance == null)
            {
                Debug.LogError("No DialogueManager in the scene!");
                return;
            }

            DialogueManager.Instance.StartDialogue(dialogue);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag)) playerInRange = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag)) playerInRange = false;
    }
}