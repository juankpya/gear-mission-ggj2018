using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoadSelection : MonoBehaviour {

    public bool isEasy;
    public bool isNormal;
    public bool isHardcore;
    private AudioSource audio;

    private void Start()
    {
        audio = GetComponent<AudioSource>();
    }

    void OnMouseUp()
    {
        if (isEasy)
        {
            audio.Play();
            //Application.LoadLevel(1);
        }
        if (isNormal)
        {
            audio.Play();
            //Application.Quit();
        }
        if (isHardcore)
        {
            audio.Play();
            //Application.Quit();
        }
    }
}
