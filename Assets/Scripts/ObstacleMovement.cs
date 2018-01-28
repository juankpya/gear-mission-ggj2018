using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleMovement : MonoBehaviour {

    public float Speed;

    private CharacterController cc;

    // Use this for initialization
    void Start () {
        cc = GetComponent<CharacterController>();
    }
	
	// Update is called once per frame
	void Update () {
        cc.Move(new Vector3(0, 0, Speed * Time.deltaTime));
    }
}
