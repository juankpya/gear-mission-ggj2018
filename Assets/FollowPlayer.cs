using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayer : MonoBehaviour {

	public GameObject player;
	public GameObject[] gearsLabels;
	public Transform spawnPoint;

public GameObject[] musics;
	// Use this for initialization
	void Start () {

	}
	
	// Update is called once per frame
	void LateUpdate () {
		transform.position = new Vector3(transform.position.x, transform.position.y, player.transform.position.z);
	}

	public void CreateLabel(int gear){
		GameObject label = Instantiate(gearsLabels[gear], spawnPoint.localPosition, spawnPoint.localRotation);
		label.transform.parent = this.transform;
		label.transform.position = spawnPoint.position;
		label.transform.rotation = spawnPoint.rotation;
		if(gear == 5){
			musics[0].SetActive(false);
			musics[1].SetActive(false);
		}
	}
		
		public void ChangeSound(int index){
			if(musics[0].activeInHierarchy)
				musics[0].SetActive(false);
				else
				musics[1].SetActive(false);

			musics[index].SetActive(true);

		}

}
