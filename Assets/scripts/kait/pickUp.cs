using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class pickUp : MonoBehaviour
{
    public int wires;
    public TextMeshProUGUI wireNum;
    public GameObject journalIndicator;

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
    }

    public void pickUpJournal(Collider journal)
    {
        journal.gameObject.SetActive(false);
        journalIndicator.SetActive(true);
    }
}
