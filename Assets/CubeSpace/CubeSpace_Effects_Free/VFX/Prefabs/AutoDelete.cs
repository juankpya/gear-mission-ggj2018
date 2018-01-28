using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoDelete : MonoBehaviour {

	private float count = 0;
	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		count = count + 1 * Time.deltaTime;
		if(count > 6)
		Destroy(this.gameObject);
	}
}
