using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowSpawn : MonoBehaviour {

	private GameObject spawn;
	// Use this for initialization
	void Start () {
		spawn = GameObject.FindGameObjectWithTag("Spawn");
		//transform.parent = spawn.transform;
	}
	
	// Update is called once per frame
	void Update () {
		//this.transform.position = spawn.transform.position;
	}
}
