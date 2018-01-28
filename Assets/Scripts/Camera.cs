using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Camera : MonoBehaviour {

    public GameObject Player;

    private Vector3 Offset;
	// Use this for initialization
	void Start () {
        Offset = transform.position - Player.transform.position;
	}
	
	// Update is called once per frame
	void LastUpdate () {
        transform.position = Player.transform.position + Offset;
	}
}
