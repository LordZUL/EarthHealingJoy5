using UnityEngine;

public class rotateButton : MonoBehaviour
{
    public float angle;
    public bool complete;

    public checkWin win;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        complete = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void clicked()
    {
        transform.Rotate(0f, 0f, 60f);
        float currentAngle = transform.localEulerAngles.z;

        GetComponent<AudioSource>().Play();

        complete = Mathf.Abs(Mathf.DeltaAngle(currentAngle, angle)) < 0.1f;

        if(complete == true)
        {
            win.checkComplete();
        }
    }
}
