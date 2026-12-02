using UnityEngine;

public class openPuzzle : MonoBehaviour
{
    public GameObject indicator;
    public GameObject puzzleMenu;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            indicator.SetActive(true);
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
    }
}
