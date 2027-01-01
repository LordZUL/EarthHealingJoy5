using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class journals : MonoBehaviour
{
    public int pageNum;
    public GameObject journal1;
    public GameObject journal2;
    public GameObject journal3;
    public GameObject journal4;
    public GameObject journal5;
    public GameObject journal6;

    public bool journ1Unlocked;
    public bool journ2Unlocked;
    public bool journ3Unlocked;
    public bool journ4Unlocked;
    public bool journ5Unlocked;
    public bool journ6Unlocked;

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
        journ1Unlocked = Inventory.collected.Contains("journal0");
        journ2Unlocked = Inventory.collected.Contains("journal1");
        journ3Unlocked = Inventory.collected.Contains("journal2");
        journ4Unlocked = Inventory.collected.Contains("journal3");
        journ5Unlocked = Inventory.collected.Contains("journal4");
        journ6Unlocked = Inventory.collected.Contains("journal5");
        newPage = Inventory.newPage;
        noPages = true;

        gameplayMap = playerInput.actions.FindActionMap("Gameplay", throwIfNotFound: true);
        uiMap = playerInput.actions.FindActionMap("UI", throwIfNotFound: true);
    }

    // Update is called once per frame
    void Update()
    {
        newPageInd.SetActive(Inventory.newPage);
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
            Inventory.newPage = false;
            newPageInd.SetActive(false);
            newPage = false;
        }
    }

    public void closeJournal()
    {
        journalOpen.SetActive(false);

        gameplayMap.Enable();
        uiMap.Enable();
    }

    public void nextPage()
    {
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
