using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleMovement : MonoBehaviour {

    private float Speed;

    private CharacterController cc;

    // Use this for initialization
    void Start () {
        cc = GetComponent<CharacterController>();
        // Port 2026: misma escala que el coche del jugador, para que el trafico se acerque
        // proporcionalmente mas despacio en las dificultades faciles.
        Speed = Random.Range(3,5) * GameSettings.Perfil.multiplicadorVelocidad;
    }
	
	// Update is called once per frame
	void Update () {
        cc.Move(new Vector3(0, 0, Speed * Time.deltaTime));
    }
}
