using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenu : MonoBehaviour {

    public bool isStart;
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
            Application.LoadLevel(1);
        }
        if (isQuit)
        {
            audio.Play();
            Application.Quit();
        }
    }
}
