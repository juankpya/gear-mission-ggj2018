using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseHover : MonoBehaviour {

	// Use this for initialization
	void Start () {
        transform.localScale += new Vector3(0, 0, 0);
    }

    void OnMouseEnter()
    {
        transform.localScale += new Vector3(0.1F, 0, 0.01f);
    }

    void OnMouseExit()
    {
        transform.localScale += new Vector3(-0.1F, 0, -0.01f);
    }

}
