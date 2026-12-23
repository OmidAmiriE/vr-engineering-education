using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;
using UnityEngine.XR.Interaction.Toolkit;

public class GunScript : MonoBehaviour
{
    public SphereCollider knobColl;
    public AudioSource AS;
    public List<Color> colors;
    private int colorIndex = 0;
    [HideInInspector]
    public Rigidbody RB;
    private BehaviourScript BS;
    public XRGrabInteractable XRG;
    //public Vector3 barrel;
    public static float shootMultiplier, remoteShootMultiplier;
    [HideInInspector]
    public Transform lastBulletShot;
    [HideInInspector]
    public Rigidbody lastBulletShotRB;
    public UnityEvent<GameObject> shotFired;
    private void Awake()
    {
        shootMultiplier = 30;
        remoteShootMultiplier = 30;
        BS = BehaviourScript.GetBS();
    }
    private void Start()
    {
        RB = GetComponent<Rigidbody>();
        if (knobColl != null)
        {
            XRG.colliders.Remove(knobColl);
        }
        if (XRG != null) 
        { 
            XRG.activated.AddListener(delegate { Shoot(); });
        }
    }
    public static void ChangeShootSpeed(float increment)
    {
        shootMultiplier += increment;
        shootMultiplier = Mathf.Clamp(shootMultiplier, 1f, 50f);
    }
    public static void ChangeRemoteShootSpeed(float increment)
    {
        remoteShootMultiplier += increment;
        remoteShootMultiplier = Mathf.Clamp(remoteShootMultiplier, 1f, 50f);
    }
    public void Shoot(bool remoteGun = false)
    {
        for (int i = 0; i < BehaviourScript.balls.Count; i++)
        {
            if (BehaviourScript.balls[i].activeSelf)
            { continue; }
            Rigidbody ballRB = BehaviourScript.balls[i].GetComponent<Rigidbody>();
            BehaviourScript.balls[i].SetActive(true);
            BehaviourScript.balls[i].transform.position = RB.position;
            BehaviourScript.balls[i].transform.rotation = RB.rotation;
            ballRB.angularVelocity = Vector3.zero;
            ballRB.position = RB.position;
            ballRB.velocity = RB.velocity;
            if (!remoteGun)
            {
                if(BS.currentPos == 3 ) // up needs fixing aswell
                {
                    ballRB.velocity = BS.remoteGun.RB.velocity;
                }
                    ballRB.AddForce(transform.forward * shootMultiplier, ForceMode.VelocityChange);
            }
            else
            {
                ballRB.AddForce(transform.forward * remoteShootMultiplier, ForceMode.VelocityChange);
            }
            ParticleSystem[] PS = BehaviourScript.balls[i].GetComponentsInChildren<ParticleSystem>(true);
            TrailRenderer TR = BehaviourScript.balls[i].GetComponentInChildren<TrailRenderer>(true);
            TR.autodestruct = false;
            TR.Clear();
            StartCoroutine(ClearOneMoreTime(TR, PS[0], PS[1]));
            //PS[0].Play();
            //PS[0].Stop();

            if (BehaviourScript.showTrail)
            {
                BehaviourScript.balls[i].transform.GetChild(0).gameObject.SetActive(true);
                TR.Clear();

                PS[0].Stop();
                PS[0].Clear();
                PS[0].Play();
            }
            else
            {
                BehaviourScript.balls[i].transform.GetChild(0).gameObject.SetActive(false);
            }
            if (BS.showLocalPathOverride &&(remoteGun || BehaviourScript.showLocalPath))
            {
                ParticleSystem.MainModule main = PS[1].main;
                main.startColor = colors[colorIndex];
                colorIndex++;
                if(colorIndex>= colors.Count)
                {
                    colorIndex = 0;
                }
                BehaviourScript.balls[i].transform.GetChild(1).gameObject.SetActive(true);
                PS[1].Stop();
                PS[1].Clear();
                PS[1].Play();
            }
            else
            {
                PS[1].Clear();
                PS[1].Stop();
                BehaviourScript.balls[i].transform.GetChild(1).gameObject.SetActive(false);
            }
            lastBulletShot = BehaviourScript.balls[i].transform;
            lastBulletShotRB = ballRB;
            AS.Play();
            StartCoroutine(DeactivateBall(BehaviourScript.balls[i], ballRB));
            shotFired.Invoke(BehaviourScript.balls[i]);
            break;
        }
    }
    IEnumerator DeactivateBall(GameObject GO, Rigidbody RB)
    {
        yield return new WaitForSeconds(4);
        RB.velocity = Vector3.zero;
        RB.angularVelocity = Vector3.zero;
        TrailRenderer TR = GO.GetComponentInChildren<TrailRenderer>(true);
        TR.Clear();
        foreach (ParticleSystem PS in GO.GetComponentsInChildren<ParticleSystem>(true))
        {
            PS.Clear();
            PS.Stop();
        }
        GO.SetActive(false);
    }
    IEnumerator ClearOneMoreTime(TrailRenderer TR, ParticleSystem PS1, ParticleSystem PS2)
    {
        yield return new WaitForFixedUpdate();
        TR.Clear();
        PS1.Clear();
        PS2.Clear();
    }
}
