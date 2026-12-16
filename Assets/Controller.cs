using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Controller : MonoBehaviour {

	public static int points = 0;
	public Material[] currentMaterials;
	public Material[] materials;
	public GameObject[] roadModels;
	public Transform zLimit;
	public float roadSize = 10;
	public int roads;
	private int lastMaterial = 0;

	private int changeMaterialCount = 0;

	private int currentBiome = 0;

	private int roadsDistance = 0;
	public int biomeChangeDist;

	public GameObject[] enemies;

	public GameObject[] obstacles;
	public GameObject item;
	public int roadWidth = 5;

	public float itemCounter = 0;

	public GameObject[] cityProps;
	public GameObject[] desertProps;

	public GameObject[] frozenProps;

	private int lastLeftPropIndex = 0;
	private int lastRightPropIndex = 0;

	private int frozenCounter = 0;
	private int desertCounter = 0;

	public Material[] biomeFloorMaterials;
	public Text text;
	public int itemDelay = 0;
	public int itemSeed = 0;

	// Use this for initialization
	void Start () {
		// Port 2026: el marcador y los engranajes son static y no se reiniciaban al volver a jugar.
		points = 0;
		Cube.gearCount = 0;
		itemSeed = Random.Range (1, 30);
	}

	// Update is called once per frame
	void Update () {
		UpdateRoad ();
		itemCounter = itemCounter + 1 * Time.deltaTime;
		//Debug.Log(itemCounter);
	}

	private void UpdateRoad () {
		for (int i = 0; i < roadModels.Length; i++) {
			if (roadModels[i].transform.position.z <= zLimit.position.z) {
				roadsDistance++;
				points++;
				DrawPoints ();

				roadModels[i].transform.position = new Vector3 (0f, 0f, roadModels[i].transform.position.z + (roadSize * (roads)));

				if (changeMaterialCount >= 1 && currentBiome == 0) {
					InstantiateLeftProps (roadModels[i].transform.position.z);
					InstantiateRightProps (roadModels[i].transform.position.z);
				}

				int rnd = Random.Range (2, 4);
				if (changeMaterialCount >= rnd && currentBiome == 1) {
					InstantiateLeftProps (roadModels[i].transform.position.z);
					InstantiateRightProps (roadModels[i].transform.position.z);
				}

				rnd = Random.Range (2, 4);
				if (changeMaterialCount >= rnd && currentBiome == 2) {
					InstantiateLeftProps (roadModels[i].transform.position.z);
					InstantiateRightProps (roadModels[i].transform.position.z);
				}

				ThrowDice (roadModels[i].transform.position.z);
				if (changeMaterialCount > 2) {
					roadModels[i].transform.GetChild (0).GetComponent<Renderer> ().material = ChangeMaterial (roadModels[i]);
					changeMaterialCount = 0;

				} else {
					roadModels[i].transform.GetChild (0).GetComponent<Renderer> ().material = currentMaterials[0];
					changeMaterialCount++;
				}

				switch (currentBiome) {
					case 0:
						roadModels[i].transform.GetChild (3).GetComponent<Renderer> ().material = biomeFloorMaterials[0];
						break;
					case 1:
						roadModels[i].transform.GetChild (3).GetComponent<Renderer> ().material = biomeFloorMaterials[1];
						break;
					case 2:
						roadModels[i].transform.GetChild (3).GetComponent<Renderer> ().material = biomeFloorMaterials[2];
						break;
				}

			}
		}

		if (roadsDistance > biomeChangeDist) {
			ChangeBioma ();
		}

	}

	private Material ChangeMaterial (GameObject road) {

		int matIndex = Random.Range (0, 3);
		if (lastMaterial == matIndex)
			if (lastMaterial < 2)
				matIndex = lastMaterial + 1;
			else
				matIndex = lastMaterial - 1;

		lastMaterial = matIndex;
		return currentMaterials[matIndex];
	}

	private void ChangeBioma () {
		switch (currentBiome) {
			case 0:
				{
					currentMaterials[0] = materials[3];
					currentMaterials[1] = materials[4];
					currentMaterials[2] = materials[5];
					currentBiome = 1;
					break;
				}

			case 1:
				{
					currentMaterials[0] = materials[6];
					currentMaterials[1] = materials[7];
					currentMaterials[2] = materials[8];
					currentBiome = 2;
					break;
				}

			case 2:
				{
					currentMaterials[0] = materials[0];
					currentMaterials[1] = materials[1];
					currentMaterials[2] = materials[2];
					currentBiome = 0;
					break;
				}
		}
		roadsDistance = 0;
	}

	private float instanceSecurityDistance = 0;
	private void InstantiateObstacles (float z) {
		switch (currentBiome) {
			case 0:
				{
					Instantiate (obstacles[0], new Vector3 (Random.Range (-roadWidth, roadWidth + 0.5f), 0, z + instanceSecurityDistance), Quaternion.identity);
					break;
				}
			case 1:
				{
					Instantiate (obstacles[1], new Vector3 (Random.Range (-roadWidth, roadWidth  + 0.5f), 0, z + instanceSecurityDistance), Quaternion.identity);
					break;
				}
			case 2:
				{
					Instantiate (obstacles[2], new Vector3 (Random.Range (-roadWidth, roadWidth  + 0.5f), 0, z + instanceSecurityDistance), Quaternion.identity);
					break;
				}
		}
	}

	private void InstantiateEnemies (float z) {
		int rnd = Random.Range(0, 3);
		switch (rnd) {
			case 0:
				{
					Instantiate (enemies[0], new Vector3 (Random.Range (-roadWidth, roadWidth  + 0.5f), 0, z + instanceSecurityDistance), Quaternion.Euler(0,180,0));
					break;
				}
			case 1:
				{
					Instantiate (enemies[1], new Vector3 (Random.Range (-roadWidth, roadWidth  + 0.5f), 0, z + instanceSecurityDistance), Quaternion.Euler(0,180,0));
					break;
				}
			case 2:
				{
					Instantiate (enemies[2], new Vector3 (Random.Range (-roadWidth, roadWidth + 0.5f), 0, z + instanceSecurityDistance), Quaternion.Euler(0,180,0));
					break;
				}
		}
	}

	private void InstantiateItem (float z) {
		Instantiate (item, new Vector3 (Random.Range (-roadWidth, roadWidth  + 0.5f), 0, z + instanceSecurityDistance), Quaternion.identity);
		itemCounter = 0f;
		itemSeed = Random.Range (1, 30);
	}

	private void CreateSomeObject (float z) {
		int rnd = 0;
		if (itemCounter > itemDelay + itemSeed) {
			rnd = 3;
		} else {
			rnd = (int) Random.Range (1, 3);
		}

		// Port 2026: en las dificultades faciles algunos tramos llegan sin trafico.
		if (rnd != 3 && Random.value > GameSettings.Perfil.probabilidadTrafico)
			return;

		switch (rnd) {
			case 1:
				{
					InstantiateEnemies (z);
					break;
				}
			case 2:
				{
					InstantiateObstacles (z);
					break;
				}
			case 3:
				{
					InstantiateItem (z);
					break;
				}
		}
	}

	private void ThrowDice (float z) {
		int rnd = Random.Range (1, 3);
		CreateSomeObject (z);
	}

	private void InstantiateLeftProps (float z) {
		switch (currentBiome) {
			case 0:
				{
					int rnd = Random.Range (0, 10);
					if (rnd == lastLeftPropIndex) {
						InstantiateLeftProps (z);
						return;
					}

					if (cityProps[rnd].CompareTag ("build"))
						Instantiate (cityProps[rnd], new Vector3 (-12, 0, z + instanceSecurityDistance), Quaternion.Euler (-90, 180, 0));
					else {
						Instantiate (cityProps[rnd], new Vector3 (Random.Range (-12, -10), 0, z + instanceSecurityDistance), Quaternion.Euler (-90, 180, 0));
					}

					lastLeftPropIndex = rnd;
					break;
				}
			case 1:
				{
					int rnd = Random.Range (0, 4);
					if (rnd == lastLeftPropIndex) {
						InstantiateLeftProps (z);
						return;
					}

					Instantiate (desertProps[rnd], new Vector3 (Random.Range (-12, -10), 0, z + instanceSecurityDistance), Quaternion.Euler (-90, 180, 0));
					lastLeftPropIndex = rnd;
					break;
				}
			case 2:
				{
					int rnd = Random.Range (0, 3);
					if (rnd == lastLeftPropIndex) {
						InstantiateLeftProps (z);
						return;
					}

					Instantiate (frozenProps[rnd], new Vector3 (Random.Range (-12, -10), 0, z + instanceSecurityDistance), Quaternion.Euler (-90, 180, 0));
					lastLeftPropIndex = rnd;
					break;
				}
		}
	}

	private void InstantiateRightProps (float z) {
		switch (currentBiome) {
			case 0:
				{
					int rnd = Random.Range (0, 10);
					if (rnd == lastRightPropIndex) {
						InstantiateRightProps (z);
						return;
					}

					if (cityProps[rnd].CompareTag ("build"))
						Instantiate (cityProps[rnd], new Vector3 (12, 0, z + instanceSecurityDistance), Quaternion.Euler (-90, 180, 0));
					else {
						Instantiate (cityProps[rnd], new Vector3 (Random.Range (12, 10), 0, z + instanceSecurityDistance), Quaternion.Euler (-90, 180, 0));
					}
					lastRightPropIndex = rnd;
					break;
				}
			case 1:
				{
					int rnd = Random.Range (0, 4);
					if (rnd == lastRightPropIndex) {
						InstantiateRightProps (z);
						return;
					}

					Instantiate (desertProps[rnd], new Vector3 (12, 0, z + instanceSecurityDistance), Quaternion.Euler (-90, 0, 0));
					lastRightPropIndex = rnd;
					break;
				}
			case 2:
				{
					int rnd = Random.Range (0, 3);
					if (rnd == lastRightPropIndex) {
						InstantiateRightProps (z);
						return;
					}

					Instantiate (frozenProps[rnd], new Vector3 (12, 0, z + instanceSecurityDistance), Quaternion.Euler (-90, 0, 0));
					lastRightPropIndex = rnd;
					break;
				}
		}
	}

	//FIX
	private void DrawPoints () {
		text.text = "KM: " + points;
		Cube.gearCount += 4;
	}

}