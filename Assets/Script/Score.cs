using System;
using UnityEngine;

public class Score : MonoBehaviour
{

    int point = 0;

    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag != "Hit")
        {
            point++;
            Debug.Log("You have Bump into a :" + point);
        }
        
    }

    void Start()
    {

    }

    
    void Update()
    {
        
    }
}
