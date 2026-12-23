using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallSoundScript : MonoBehaviour
{
    public AudioSource AS;
    private Rigidbody RB;
    private void Start()
    {
        RB = GetComponent<Rigidbody>();
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (Vector3.Dot(collision.relativeVelocity, (RB.position - collision.GetContact(0).point).normalized) < 7) return;
        AS.Play();
    }

}
