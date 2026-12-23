using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class test : MonoBehaviour
{
    private Rigidbody body;
    void Start()
    {
        body = GetComponent<Rigidbody>();
        body.maxAngularVelocity = 2;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void FixedUpdate()
    {
        //Debug.Log(body.angularVelocity);
    }
}
