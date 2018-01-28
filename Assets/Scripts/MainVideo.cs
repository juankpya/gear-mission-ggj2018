using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainVideo : MonoBehaviour {

    private float CountDown = 1;

    // Use this for initialization
    void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
        CountDown = CountDown + 1 * Time.deltaTime;
        if (CountDown > 31)
        {
            Application.LoadLevel(1);
        }
    }
}
