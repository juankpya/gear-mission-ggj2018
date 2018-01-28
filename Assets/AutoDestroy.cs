using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoDestroy : MonoBehaviour {

	private Transform zLimit;

	// Use this for initialization
	void Start () {
		zLimit = GameObject.FindGameObjectWithTag("zLimit").transform;
	}
	
	// Update is called once per frame
	void Update () {
		if(transform.position.z < zLimit.position.z)
			Destroy(this.gameObject);
	}
}
