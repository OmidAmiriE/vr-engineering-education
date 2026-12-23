using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BasketScript : MonoBehaviour
{
    public ParticleSystem PS;
    public UnityEvent goal;
    private void OnTriggerEnter(Collider other)
    {
        PS.Play();
        goal.Invoke();
    }
    
}
