using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateCube : MonoBehaviour
{
    public float speed = 50f;
    bool rotateOn = false;

    // Use this for initialization
    void Start()
    {
    }
    // Update is called once per frame
    void Update()
    {
        if (rotateOn)
            transform.Rotate(Vector3.up, speed * Time.deltaTime);
    }
    
    public void spinCubeOn()
    {
        rotateOn = true;
    }
    public void spinCubeOff()
    {
        rotateOn = false;
    }
}
