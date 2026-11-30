using UnityEngine;
using UnityEngine.UI;

public class axe : MonoBehaviour
{
    public bool startTrack = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Axe()
    {
        if (startTrack == false)
        {
            startTrack = true;
        }
        else
        {
            startTrack = false;
        }
    }
}
