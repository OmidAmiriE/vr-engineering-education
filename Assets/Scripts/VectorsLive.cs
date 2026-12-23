using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VectorsLive : MonoBehaviour
{
    public Rigidbody mainPlank;
    public Rigidbody currentBallRB;
    public Transform currentBall;
    public GunScript remoteGS;
    public Transform forwardGlobal, corriolisAccelVector, relativeVel;
    void Start()
    {
        remoteGS.shotFired.AddListener(delegate { currentBall = remoteGS.lastBulletShot; currentBallRB = currentBall.GetComponent<Rigidbody>(); });
    }

    // Update is called once per frame
    void Update()
    {
        if (currentBall == null || !currentBall.gameObject.activeSelf) return;
        Vector3 Vab = (currentBallRB.velocity - remoteGS.RB.velocity);
        corriolisAccelVector.up = -Vector3.Cross(mainPlank.angularVelocity, Vab);
        //corriolisAccelVector.up = currentBall.position;
        forwardGlobal.up = currentBallRB.velocity;
        relativeVel.up = currentBallRB.velocity - remoteGS.RB.velocity - Vector3.Cross( mainPlank.angularVelocity , (currentBallRB.position - remoteGS.RB.position));
        //relativeVel.up = 
        transform.position = currentBall.position;

    }
    public void TurnAllOffExcept(Transform TF)
    {
        forwardGlobal.gameObject.SetActive(false);
        corriolisAccelVector.gameObject.SetActive(false);
        relativeVel.gameObject.SetActive(false);
        TF.gameObject.SetActive(true);

    }
    public void TurnOffOn(bool yes)
    {
        gameObject.SetActive(yes);
    }
}
