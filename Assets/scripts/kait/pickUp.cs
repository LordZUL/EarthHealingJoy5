using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class pickUp : MonoBehaviour
{
    public int wires;
    public TextMeshProUGUI wireNum;
    public GameObject journalIndicator;
    public GameObject pickUpUI;

    public journals journalHub;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        wires = 0;
        wireNum.text = $"{wires}/5";
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void pickUpWire(Collider wire)
    {
        wire.gameObject.SetActive(false);
        wires++;
        wireNum.text = $"{wires}/5";
        pickUpUI.SetActive(false);
    }

    public void pickUpJournal(Collider journal)
    {
        journal.gameObject.SetActive(false);
        journalIndicator.SetActive(true);
        pickUpUI.SetActive(false);

        int journalNum = journal.GetComponent<linkJournal>().journalNum;

        switch (journalNum)
        {
            case 0:
                journalHub.journ1Unlocked = true;
                break;
            case 1:
                journalHub.journ2Unlocked = true;
                break;
            case 2:
                journalHub.journ3Unlocked = true;
                break;
            default:
                break;
        }

        journalHub.newPage = true;
    }
}
