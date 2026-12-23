using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquationBoardScript : MonoBehaviour
{
    public TMPro.TMP_Text ballSpeed, viewerSpeed, wText, relativeDist, relativeSpeed;
    private BehaviourScript BS;
    public GunScript remoteGS;
    private void Start()
    {
        BS = BehaviourScript.GetBS();
    }
    void FixedUpdate()
    {
        if(remoteGS.lastBulletShot != null && remoteGS.lastBulletShot.gameObject.activeSelf)
        {
            relativeDist.text = Vector3.Distance(remoteGS.transform.position, remoteGS.lastBulletShot.position).ToString("0.0");
            relativeSpeed.text = Vector3.Magnitude(remoteGS.lastBulletShotRB.velocity - remoteGS.RB.velocity).ToString("0.0");
        }
        else
        {
            relativeSpeed.text = 0.ToString();
            viewerSpeed.text = 0.ToString();
            relativeDist.text = 0.ToString();
        }
        viewerSpeed.text = remoteGS.RB.velocity.magnitude.ToString("0.0");
        ballSpeed.text = GunScript.remoteShootMultiplier.ToString();
        wText.text = BS.CF.torque.y.ToString();
    }
}
