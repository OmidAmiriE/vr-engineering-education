using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class GunRack : MonoBehaviour
{
    private XRGrabInteractable XRG;
    public GameObject Gun;
    private Rigidbody RB;
    private void Awake()
    {
        RB = Gun.GetComponent<Rigidbody>();
        XRG = Gun.GetComponent<XRGrabInteractable>();
    }
    public void Attach()
    {
        //Debug.Log("ATTACH: " + gameObject.name);
        RB.isKinematic = true;
        XRG.selectEntered.AddListener(delegate {Detach();});
        XRG.selectExited.AddListener(delegate {RB.isKinematic = false; XRG.selectExited.RemoveAllListeners(); });
        Gun.transform.SetParent(transform);
        Gun.transform.localPosition = Vector3.zero;
        Gun.transform.localRotation = Quaternion.identity;
    }
    public void Detach()
    {
        //Debug.Log("DETACH: " + gameObject.name);
        Gun.transform.SetParent(null);
        RB.isKinematic = false;
        XRG.selectEntered.RemoveAllListeners();
    }
    
}
