using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class journals : MonoBehaviour
{
    public int pageNum;
    public GameObject journal1;
    public GameObject journal2;
    public GameObject journal3;

    public bool journ1Unlocked;
    public bool journ2Unlocked;
    public bool journ3Unlocked;

    public bool newPage;
    public bool noPages;

    public GameObject journalOpen;
    public GameObject noPagesText;

    public PlayerInput playerInput;

    public InputActionMap gameplayMap;
    public InputActionMap uiMap;
    public GameObject newPageInd;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pageNum = 0;
        journ1Unlocked = false;
        journ2Unlocked = false;
        journ3Unlocked = false;
        newPage = false;
        noPages = true;

        gameplayMap = playerInput.actions.FindActionMap("Gameplay", throwIfNotFound: true);
        uiMap = playerInput.actions.FindActionMap("UI", throwIfNotFound: true);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void openJournals()
    {
        Debug.Log("journal clicked");
        journalOpen.SetActive(true);
        uiMap.Enable();
        gameplayMap.Disable();

        if (journ1Unlocked)
        {
            journal1.SetActive(true);
            journal2.SetActive(false);
            journal3.SetActive(false);
            noPagesText.SetActive(false);
            pageNum = 0;
        }
        else if (journ2Unlocked)
        {
            journal2.SetActive(true);
            journal1.SetActive(false);
            journal3.SetActive(false);
            noPagesText.SetActive(false);
            pageNum = 1;
        }
        else if (journ3Unlocked)
        {
            journal3.SetActive(true);
            journal2.SetActive(false);
            journal1.SetActive(false);
            noPagesText.SetActive(false);
            pageNum = 2;
        }
        else
        {
            noPagesText.SetActive(true);
        }

        if (newPage)
        {
            newPageInd.SetActive(false);
            newPage = false;
        }
    }

    public void closeJournal()
    {
        Debug.Log("close clicked");
        journalOpen.SetActive(false);
        Debug.Log("journalOpen = " + journalOpen.name + " | active now: " + journalOpen.activeSelf, journalOpen);
        gameplayMap.Enable();
        uiMap.Enable();
    }

    /*public void closeJournal()
    {
        Debug.Log("close clicked");     // in closeJournal()
        Debug.Log("next clicked");      // in nextPage()
        Debug.Log("previous clicked");  // in previousPage()
        journalOpen.SetActive(false);

        gameplayMap.Enable();
        uiMap.Enable();
    }*/

    public void nextPage()
    {
        Debug.Log("next clicked");      // in nextPage()
        switch (pageNum)
        {
            case 0:
                if (journ2Unlocked)
                {
                    journal2.SetActive(true);
                    journal1.SetActive(false);
                }
                else if (journ3Unlocked)
                {
                    journal3.SetActive(true);
                    journal1.SetActive(false);
                    pageNum++;
                }
                break;
            case 1:
                if (journ3Unlocked)
                {
                    journal3.SetActive(true);
                    journal2.SetActive(false);
                }
                else if (journ1Unlocked)
                {
                    journal1.SetActive(true);
                    journal2.SetActive(false);
                    pageNum++;
                }
                break;
            case 2:
                if (journ1Unlocked)
                {
                    journal1.SetActive(true);
                    journal3.SetActive(false);
                }
                else if (journ2Unlocked)
                {
                    journal2.SetActive(true);
                    journal3.SetActive(false);
                    pageNum++;
                }
                break;

            default:
                return;
        }
        pageNum++;
        if (pageNum > 2)
        {
            pageNum = 0;
        }
    }

    public void previousPage()
    {
        Debug.Log("next clicked");      // in nextPage()
        switch (pageNum)
        {
            case 0:
                if (journ3Unlocked)
                {
                    journal3.SetActive(true);
                    journal1.SetActive(false);
                }
                else if (journ2Unlocked)
                {
                    journal2.SetActive(true);
                    journal1.SetActive(false);
                    pageNum--;
                }
                break;
            case 1:
                if (journ1Unlocked)
                {
                    journal1.SetActive(true);
                    journal2.SetActive(false);
                }
                else if (journ3Unlocked)
                {
                    journal3.SetActive(true);
                    journal2.SetActive(false);
                    pageNum--;
                }
                break;
            case 2:
                if (journ2Unlocked)
                {
                    journal2.SetActive(true);
                    journal3.SetActive(false);
                }
                else if (journ1Unlocked)
                {
                    journal1.SetActive(true);
                    journal3.SetActive(false);
                    pageNum--;
                }
                break;

            default:
                break;
        }
        pageNum--;
        if (pageNum < 0)
        {
            pageNum = 2;
        }
    }
}
