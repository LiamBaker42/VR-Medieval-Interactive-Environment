using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomPostion : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(RePositionWithDelay());
    }
    IEnumerator RePositionWithDelay()
    {
        while (true)
        {
            SetRandomPosition();
            yield return new WaitForSeconds(5);
        }
    }
    void SetRandomPosition()
    {
        float x = Random.Range(10.0f, 50.0f);
        float z = Random.Range(30.0f, 70.0f);
        Debug.Log("X,Z: " + x.ToString("F2") + ", " +
        z.ToString("F2"));
        transform.position = new Vector3(x, 10.0f, z);
    }
}