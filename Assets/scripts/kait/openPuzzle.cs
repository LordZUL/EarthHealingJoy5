using UnityEngine;
using UnityEngine.InputSystem;

public class openPuzzle : MonoBehaviour
{
    public GameObject indicator;
    public PlayerInput playerInput;

    public bool puzzleDone;
    public GameObject puzzleMenu;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        puzzleDone = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            if (puzzleDone == false)
            {
                indicator.SetActive(true);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            indicator.SetActive(false);
        }
    }

    public void StartPuzzle()
    {
        puzzleMenu.SetActive(true);
        indicator.SetActive(false);
        playerInput.SwitchCurrentActionMap("UI");
    }

    public void EndPuzzle()
    {
        puzzleMenu.SetActive(false);
        indicator.SetActive(false);
        puzzleDone = true;
        playerInput.SwitchCurrentActionMap("Gameplay");
    }
}
