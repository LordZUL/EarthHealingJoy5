using UnityEngine;
using UnityEngine.Events;

public class checkWin : MonoBehaviour
{
    public GameObject winScreen;
    public UnityEvent onWin;
    bool notified;
    bool done;

    [ContextMenu("Test Win")]
    void TestWin()
    {
        onWin.Invoke();
    }

    void Start()
    {
        done = false;
    }

    void Update()
    {
        if (done == true)
        {
            winScreen.SetActive(true);
        }
    }

    public void checkComplete()
    {
        done = false;
        bool tempdone = false;

        foreach (Transform child in transform)
        {
            rotateButton script = child.GetComponent<rotateButton>();

            if (script != null)
            {
                if (script.complete == true)
                {
                    tempdone = true;
                }
                else
                {
                    tempdone = false;
                    return;
                }
            }
        }

        if (tempdone == true)
        {
            done = true;
            if (!notified)
            {
                notified = true;
                onWin.Invoke();
            }
        }
    }
}