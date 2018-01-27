using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cube : MonoBehaviour {
    public float Speed;

    private float Elevation = 0;

    public float LeftLimit;

    public float RightLimit;

    public GameObject[] PlayerModels; // 0= Monster Truck, 1 = Marcha 1, 2 = Marcha 2, 3 = Marcha 3, 4 = Marcha 4, 5 = Marcha 5, 6 = Cohete

    private int ActualState = 1;

    private int State = 1;

    private int PreState = 1;

    private float CountDown = 1;

    private Vector3 Size;

    private CharacterController cc;



	// Use this for initialization
	void Start () {
        cc = GetComponent<CharacterController>();
	}
	
	// Update is called once per frame
	void Update () {
        CheckState();
        //transform.Translate(Input.GetAxis("Horizontal") * Speed/4 * Time.deltaTime , (Elevation * Time.deltaTime) * Time.deltaTime , Speed * Time.deltaTime);
        cc.Move(new Vector3(Input.GetAxis("Horizontal") * Speed / 2 * Time.deltaTime, (Elevation * Time.deltaTime) * Time.deltaTime, Speed * Time.deltaTime));
        if (Input.GetAxis("Horizontal") < 0)
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(new Vector3(0,-45,0)), Speed/2 * Time.deltaTime);
        }
        else if (Input.GetAxis("Horizontal") > 0)
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(new Vector3(0, 45, 0)), 1 * Speed/2 * Time.deltaTime);
        }
        else if (Input.GetAxis("Horizontal") == 0)
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(new Vector3(0, 0, 0)), 1 * Speed * Time.deltaTime);
        }
        float newX = Mathf.Clamp(transform.position.x, LeftLimit, RightLimit);
        transform.position = new Vector3(newX, transform.position.y, transform.position.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PowerUp"))
        {
            //Destroy(other.gameObject);
            CountDown = 0;
            other.gameObject.SetActive(false);
            if(ActualState != 0)
            {
                PreState = ActualState;
            }
            ChangeModel(0);

            
        }

        else if (other.gameObject.CompareTag("Obstacle"))
        {
            //Destroy(other.gameObject);
            
            other.gameObject.SetActive(false);
            if (ActualState != 1 && ActualState != 0)
            {
                ChangeModel(ActualState - 1);
            }
        }

        else if (other.gameObject.CompareTag("Buffer"))
        {
            //Destroy(other.gameObject);

            other.gameObject.SetActive(false);
            StartCoroutine(Prueba());

            

        }
    }

    private IEnumerator Prueba()
    {
        while (ActualState == 0)
        {
            //yield return new WaitUntil(() => ActualState != 0);

            yield return null;
        }

        if (ActualState != 6 && ActualState != 0)
        {
            ChangeModel(ActualState + 1);
        }

    }

    public void ChangeModel(int model)
    {
        PlayerModels[ActualState].gameObject.SetActive(false);

        PlayerModels[model].gameObject.SetActive(true);

        ActualState = model;
    }

    private void CheckState()
    {
        switch (ActualState)
        {
            case 0:
                Speed = 10;
                CountDown = CountDown + 1 * Time.deltaTime;
                if (CountDown > 5){
                    ChangeModel(PreState);
                }
                break;
            case 1:
                Speed = 5;
                break;
            case 2:
                Speed = 6;
                break;
            case 3:
                Speed = 7;
                break;
            case 4:
                Speed = 8;
                break;
            case 5:
                Speed = 8;
                break;
            case 6:
                Speed = 0;
                Elevation = 60;
                break;
        }
    }
}
