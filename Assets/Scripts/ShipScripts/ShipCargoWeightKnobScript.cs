using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ShipCargoKnobScript : MonoBehaviour
{
    // Start is called before the first frame update
    [HideInInspector]
    public XRSimpleInteractable XRS;
    private float previousNumRot;
    private Transform hand;
    private Vector3 startingHandRot, startingKnobRot, oldTransForward;
    private bool isSelected = false;
    protected BehaviourScriptShip BS;
    private void Awake()
    {
        XRS = GetComponent<XRSimpleInteractable>();
        BS = BehaviourScriptShip.GetBSShip();
    }
    public void SelectEntered()
    {
        isSelected = true;
        hand = XRS.interactorsSelecting.First().transform;
        startingKnobRot = transform.right;
        startingHandRot = Vector3.ProjectOnPlane(hand.right, transform.forward);
        previousNumRot = 0;
        oldTransForward = transform.forward;
        StartCoroutine(RecursiveKnobUpdate());
    }
    public void SelectExited()
    {
        isSelected = false;
    }
    IEnumerator RecursiveKnobUpdate()
    {
        //float rotationAmount = (Vector3.SignedAngle(transform.right, startingKnobRot, transform.forward) - Vector3.SignedAngle( startingHandRot, hand.right, hand.forward));
        float rotationAmount = Vector3.SignedAngle(Vector3.ProjectOnPlane(startingHandRot, oldTransForward), startingKnobRot, oldTransForward)
            - Vector3.SignedAngle(Vector3.ProjectOnPlane(hand.right, transform.forward), transform.right, transform.forward);
        //Debug.Log(rotationAmount);
        transform.Rotate(0, 0, rotationAmount);
        previousNumRot += rotationAmount;
        //if (rotationAmount * rotationAmount > 1 )
        //{
        if (previousNumRot * previousNumRot > 300)
        {

            //BS.ChangeSimulationSpeed(Mathf.Sign(rotationAmount) * 0.2f);
            OutputValue(rotationAmount);
            previousNumRot = 0;
        }
        //}
        startingKnobRot = transform.right;
        startingHandRot = hand.right;
        oldTransForward = transform.forward;
        if (isSelected)
        {
            yield return new WaitForEndOfFrame();
            StartCoroutine(RecursiveKnobUpdate());
        }
    }
    public void OutputValue(float output)
    {
        BS.SetWeight(Mathf.Sign(output) * 500f);
    }
}
