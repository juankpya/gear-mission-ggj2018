using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleMovement : MonoBehaviour {

    private float Speed;

    private CharacterController cc;

    // Use this for initialization
    void Start () {
        cc = GetComponent<CharacterController>();
        Speed = Random.RandomRange(3,5);
    }
	
	// Update is called once per frame
	void Update () {
        cc.Move(new Vector3(0, 0, Speed * Time.deltaTime));
    }
}
