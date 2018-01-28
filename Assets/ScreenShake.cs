using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScreenShake : MonoBehaviour {

 	public float ShakeY = 0f;
    private float ShakeYSpeed = 0.8f;
    public void setShake(float someY)
    {
        ShakeY = someY;
    }
   
    void Update()
    {
        Vector3 _newPosition = new Vector3(ShakeY, 0,ShakeY);
        if (ShakeY < 0)
        {
            ShakeY *= ShakeYSpeed;
        }
        ShakeY = -ShakeY;
        transform.Translate(_newPosition, Space.Self);
    }
}
