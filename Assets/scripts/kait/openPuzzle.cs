using UnityEngine;
using UnityEngine.InputSystem;

public class openPuzzle : MonoBehaviour
{
    public GameObject indicator;
    public GameObject needMore;
    public PlayerInput playerInput;

    public pickUp pick;

    public bool puzzleDone;
    public GameObject puzzleMenu;
    public GameObject puzzle;
    public GameObject instructions;

    public InputActionMap gameplayMap;
    public InputActionMap uiMap;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        puzzleDone = false;

        gameplayMap = playerInput.actions.FindActionMap("Gameplay", throwIfNotFound: true);
        uiMap = playerInput.actions.FindActionMap("UI", throwIfNotFound: true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            if (pick.wires == 5)
            {
                if (puzzleDone == false)
                {
                    indicator.SetActive(true);
                }
            }
            else
            {
                if (puzzleDone == false)
                {
                    needMore.SetActive(true);
                }
            }
            
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            if (pick.wires == 5)
            {
                if (puzzleDone == false)
                {
                    indicator.SetActive(false);
                }
            }
            else
            {
                if (puzzleDone == false)
                {
                    needMore.SetActive(false);
                }
            }
        }
    }

    public void StartPuzzle()
    {
        if (pick.wires == 5)
        {
            puzzleMenu.SetActive(true);
            indicator.SetActive(false);
            uiMap.Enable();
            gameplayMap.Disable();
        }
    }

    public void EndPuzzle()
    {
        puzzleMenu.SetActive(false);
        indicator.SetActive(false);
        puzzleDone = true;
        uiMap.Enable();
        gameplayMap.Enable();
    }

    public void startButton()
    {
        puzzle.SetActive(true);
        instructions.SetActive(false);
    }
}
