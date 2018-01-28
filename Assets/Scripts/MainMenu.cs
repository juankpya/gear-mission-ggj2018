using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenu : MonoBehaviour {

    public bool isStart;
    public bool isCredit;
    public bool isQuit;
    private AudioSource audio;

    private void Start()
    {
        audio = GetComponent<AudioSource>();
    }

    void OnMouseUp()
    {
        if (isStart)
        {
            audio.Play();
            Application.LoadLevel(2);
        }

        if (isCredit)
        {
            audio.Play();
            Application.LoadLevel(3);
        }

        if (isQuit)
        {
            audio.Play();
            Application.Quit();
        }
    }
}
