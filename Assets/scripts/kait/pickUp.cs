using TMPro;
using UnityEngine;

public class pickUp : MonoBehaviour
{
    public int wires;
    public TextMeshProUGUI wireNum;
    public GameObject journalIndicator;
    public GameObject pickUpUI;

    public journals journalHub;

    void Start()
    {
        wires = Inventory.wireCount;
        if (wireNum != null)
        {
            wireNum.text = $"{wires}/5";
        }

            if (journalHub == null) return;
        if (Inventory.collected.Contains("journal0")) UnlockJournal(0);
        if (Inventory.collected.Contains("journal1")) UnlockJournal(1);
        if (Inventory.collected.Contains("journal2")) UnlockJournal(2);
    }

    public void pickUpWire(Collider wire)
    {
        wire.GetComponent<Collectible>().Collect();
        wires = ++Inventory.wireCount;
        wireNum.text = $"{wires}/5";
        pickUpUI.SetActive(false);
    }

    public void pickUpJournal(Collider journal)
    {
        Debug.Log("Picking up journal " + journal.GetComponent<linkJournal>().journalNum);
        int journalNum = journal.GetComponent<linkJournal>().journalNum;
        journal.GetComponent<Collectible>().Collect();
        pickUpUI.SetActive(false);

        Inventory.collected.Add("journal" + journalNum);
        Inventory.newPage = true;
        UnlockJournal(journalNum);
        journalHub.newPage = true;
    }

    void UnlockJournal(int num)
    {
        journalIndicator.SetActive(true);
        if (num == 0) journalHub.journ1Unlocked = true;
        if (num == 1) journalHub.journ2Unlocked = true;
        if (num == 2) journalHub.journ3Unlocked = true;
    }
}
