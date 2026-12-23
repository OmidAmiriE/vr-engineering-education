using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;
using static UnityEngine.Rendering.DebugUI;

public class BehaviourScriptShip : MonoBehaviour
{
    // Start is called before the first frame update
    public int currentPos;
    private bool isRight;
    public GameObject arrowB, arrowCM, arrowWeig, metaCent;
    public GameObject arrowB_FORW, arrowCM_FORW, arrowWeig_FORW, metaCent_FORW;
    public float reduceAmount, firstWeight;
    private float rightSideMass = 2000;
    private float forwardMass = 2000;
    public float totalMass;
    public TMPro.TMP_Text draft, loadedDisp, roll, pitch, rightingArmRoll, rightingArmPitch , distance, weightRight;
    public bool isRotating;
    public GameObject ship, knobAndCanvas;
    private Transform shipT;
    private Vector3 firstShipTpos;
    private Rigidbody RBship;
    private ConstantForce CF;
    public Vector3 originalCM, originalCB;
    public Transform XRorig;
    public Transform CM, CB;
    public List<Transform> locations;
    public List<Transform> tab_locations;
    public GameObject rightSideContainer1;
    public GameObject forwSideContainer1;
    public GameObject buttonsParent, buttonsParent2;
    public GameObject table1, table2;
    public XRSimpleInteractable buttonRight, buttonLeft;
    public static BehaviourScriptShip GetBSShip()       
    {
        return GameObject.FindGameObjectWithTag("SceneManager").GetComponent<BehaviourScriptShip>();
    }
    public void ResetScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
     void Start()
    {


        //objsToControlAll.Add(objectsToControlLearnScenarioTUp);
        //objsToControlAll.Add(objectsToControlLearnScenarioT1);
        //objsToControlAll.Add(objectsToControlLearnScenarioTLift);
        //objsToControlAll.Add(objectsToControlLearnScenarioTRot);

        buttonRight.selectEntered.AddListener(delegate { RightSide(); });
        buttonLeft.selectEntered.AddListener(delegate { LeftSide(); });
        CF = ship.GetComponent<ConstantForce>();
        shipT = ship.GetComponent<Transform>();
        firstShipTpos = shipT.position;
        RBship = ship.GetComponent<Rigidbody>();
        loadedDisp.text = String.Format("{0:0#}", RBship.mass);
        totalMass = RBship.mass;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (metaCent.activeSelf)
        {
            metaCent.transform.position = new Vector3(metaCent.transform.position.x, shipT.position.y, shipT.position.z);
        }
        if (arrowB.activeSelf)
        {
            arrowB.transform.position = new Vector3(arrowB.transform.position.x, CB.position.y, CB.position.z) ;
        }
        if (arrowCM.activeSelf)
        {
            arrowCM.transform.position = new Vector3(arrowCM.transform.position.x, CM.position.y, CM.position.z);
        }
        if (arrowWeig.activeSelf)
        {
            arrowWeig.transform.position = new Vector3(arrowWeig.transform.position.x, rightSideContainer1.transform.position.y, rightSideContainer1.transform.position.z);
        }


        if (metaCent_FORW.activeSelf)
        {
            metaCent_FORW.transform.position = new Vector3(shipT.position.x, shipT.position.y, metaCent_FORW.transform.position.z);
        }
        if (arrowB_FORW.activeSelf)
        {
            arrowB_FORW.transform.position = new Vector3(CB.position.x, CB.position.y, arrowB_FORW.transform.position.z);
        }
        if (arrowCM_FORW.activeSelf)
        {
            arrowCM_FORW.transform.position = new Vector3(CM.position.x, CM.position.y, arrowCM_FORW.transform.position.z);
        }
        if (arrowWeig_FORW.activeSelf)
        {
            arrowWeig_FORW.transform.position = new Vector3(forwSideContainer1.transform.position.x, forwSideContainer1.transform.position.y, arrowWeig_FORW.transform.position.z);
        }
        roll.text = (360 - (int)ship.transform.rotation.eulerAngles.z).ToString();
        pitch.text = (360 - (int)ship.transform.rotation.eulerAngles.x).ToString();
        CB.position = new Vector3(RBship.position.x, CB.position.y, RBship.position.z);
        if (rightSideContainer1.activeSelf)
        {
            RBship.AddForceAtPosition(new Vector3(0,  - rightSideMass *  9.8f / reduceAmount, 0), rightSideContainer1.transform.position, ForceMode.Force);
        }
        if (forwSideContainer1.activeSelf)
        {
            RBship.AddForceAtPosition(new Vector3(0, (-forwardMass *.1f) * 9.8f / reduceAmount, 0), new Vector3(forwSideContainer1.transform.position.x, forwSideContainer1.transform.position.y, forwSideContainer1.transform.position.z)  , ForceMode.Force);
        }
        RBship.AddForceAtPosition(new Vector3(0,(totalMass - (forwardMass *.9f)) * 9.8f/ reduceAmount, 0), CB.position,ForceMode.Force);
        RBship.AddForceAtPosition(new Vector3(0, -RBship.mass * 9.8f/ reduceAmount, 0), RBship.worldCenterOfMass, ForceMode.Force);

        rightingArmRoll.text = String.Format("{0:0}", (RBship.mass * 9.8f * (Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(CB.position - RBship.worldCenterOfMass, Vector3.up), Vector3.right).magnitude / 1000)));

        rightingArmPitch.text = String.Format("{0:0}", (RBship.mass * 9.8f * (Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(CB.position - RBship.worldCenterOfMass, Vector3.up), Vector3.forward).magnitude / 1000)));
        //rightingArmPitch.text = String.Format("{0:0}", (RBship.mass * 9.8f * (Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(CB.position - RBship.worldCenterOfMass, Vector3.up),Vector3.forward).magnitude / 1000)));
        //RBship.AddForceAtPosition(new Vector3(0, -RBship.mass, 0), RBship.worldCenterOfMass, ForceMode.Force);
    }
    public void RightSide()
    {
        if (currentPos == 1) {
            BackwardSide(); return;
        }
        isRight = true;
        metaCent.SetActive(true);
        arrowB.SetActive(true);
        arrowCM.SetActive(true);
        arrowWeig.SetActive(true);
        rightSideContainer1.SetActive(true);
        buttonsParent.SetActive(false);
        totalMass += 100;
        loadedDisp.text = String.Format("{0:0#}", RBship.mass + rightSideMass);
        draft.text = String.Format("{0:0.0#}", 4.3 + (RBship.mass + rightSideMass) / 5000);
        knobAndCanvas.SetActive(true);
        shipT.position = firstShipTpos - new Vector3(0, (RBship.mass + rightSideMass) / 5000, 0);
    }
    public void LeftSide()
    {
        if (currentPos == 1)
        {
            ForwardSide(); return;
        }
        isRight = false;
        metaCent.SetActive(true);
        arrowB.SetActive(true);
        arrowCM.SetActive(true);
        arrowWeig.SetActive(true);
        rightSideContainer1.SetActive(true);
        rightSideContainer1.transform.localPosition = new Vector3(-rightSideContainer1.transform.localPosition.x, rightSideContainer1.transform.localPosition.y, rightSideContainer1.transform.localPosition.z);
        rightSideContainer1.transform.Rotate(new Vector3(0, 0, 180));
        buttonsParent.SetActive(false);
        totalMass += 100;
        loadedDisp.text = String.Format("{0:0#}", RBship.mass + rightSideMass);
        draft.text = String.Format("{0:0.0#}", 4.3 + (RBship.mass + rightSideMass) / 5000);
        knobAndCanvas.SetActive(true);
        shipT.position = firstShipTpos - new Vector3(0, (RBship.mass + rightSideMass) / 5000, 0);
    }
    public void ForwardSide()
    {
        metaCent_FORW.SetActive(true);
        arrowB_FORW.SetActive(true);
        arrowCM_FORW.SetActive(true);
        arrowWeig_FORW.SetActive(true);
        forwSideContainer1.SetActive(true);
        buttonsParent.SetActive(false);
        totalMass += 100;
        loadedDisp.text = String.Format("{0:0#}", RBship.mass + forwardMass + rightSideMass);
        draft.text = String.Format("{0:0.0#}", 4.3 + (RBship.mass + forwardMass + rightSideMass) / 5000);
        knobAndCanvas.SetActive(true);
        shipT.position = firstShipTpos - new Vector3(0, (RBship.mass + forwardMass + rightSideMass) / 5000, 0);
    }
    public void BackwardSide()
    {
        metaCent_FORW.SetActive(true);
        arrowB_FORW.SetActive(true);
        arrowCM_FORW.SetActive(true);
        arrowWeig_FORW.SetActive(true);
        forwSideContainer1.SetActive(true);
        forwSideContainer1.transform.localPosition = new Vector3(-forwSideContainer1.transform.localPosition.x, forwSideContainer1.transform.localPosition.y, forwSideContainer1.transform.localPosition.z);
        forwSideContainer1.transform.Rotate(new Vector3(0, 0, 180));
        buttonsParent.SetActive(false);
        totalMass += 100;
        loadedDisp.text = String.Format("{0:0#}", RBship.mass + forwardMass + rightSideMass);
        draft.text = String.Format("{0:0.0#}", 4.3 + (RBship.mass + forwardMass+ rightSideMass) / 5000);
        knobAndCanvas.SetActive(true);
        shipT.position = firstShipTpos - new Vector3(0, (RBship.mass + forwardMass +  rightSideMass) / 5000, 0);
    }
    public void PutDamage()
    {
        
    }
    public void SetDistance(float dist)
    {
        if (currentPos == 0)
        {
            float newX = Mathf.Clamp(Mathf.Abs(rightSideContainer1.transform.localPosition.x) + dist, 1, 20);
            rightSideContainer1.transform.localPosition = new Vector3(newX * (isRight ? 1 : -1), rightSideContainer1.transform.localPosition.y, rightSideContainer1.transform.localPosition.z);
            distance.text = String.Format("{0:0#}", (+Mathf.Abs(rightSideContainer1.transform.localPosition.x)));
        }
        else
        {
            float newX = Mathf.Clamp(Mathf.Abs(forwSideContainer1.transform.localPosition.z) + dist, 1, 40);
            forwSideContainer1.transform.localPosition = new Vector3(forwSideContainer1.transform.localPosition.x, forwSideContainer1.transform.localPosition.y, newX * (isRight ? 1 : -1));
            distance.text = String.Format("{0:0#}", (+Mathf.Abs(forwSideContainer1.transform.localPosition.z)));
        }
    }
    public void SetWeight(float weight)
    {
        float disst = Mathf.Clamp(weight , 500, 10000);
        if(currentPos == 1)
        {
            forwardMass += weight;
            forwardMass = Mathf.Clamp(forwardMass, 500, 10000);
            weightRight.text = String.Format("{0:0#}", forwardMass);
        }
        else
        {
            
        rightSideMass  += weight;
        rightSideMass =  Mathf.Clamp(rightSideMass, 500, 10000);
            weightRight.text = String.Format("{0:0#}", rightSideMass);
        }
        totalMass = RBship.mass + rightSideMass + forwardMass;
        loadedDisp.text = String.Format("{0:0#}", RBship.mass + rightSideMass + forwardMass);
        draft.text = String.Format("{0:0.0#}", 4 + (RBship.mass + rightSideMass + forwardMass) / 5000);
        shipT.position = firstShipTpos - new Vector3(0, (RBship.mass + rightSideMass + forwardMass) / 5000, 0);
    }
    public void GoToPos(int pos)
    {
        //if(gunSocketUpSOCK.hasSelection)
        //    gunSocketUpSOCK.EndManualInteraction();
        //if (gunSocketRotSOCK.hasSelection)
        //    gunSocketRotSOCK.EndManualInteraction();
        //XRorig.SetParent(null, true);
        //table1.SetActive(false);
        //table2.SetActive(false);
        table1.transform.position = tab_locations[pos].position;
        table1.transform.rotation = tab_locations[pos].rotation;
        buttonsParent.SetActive(false);
        knobAndCanvas.SetActive(false); 
        switch (pos)
        {
            case 0:
                SetChar(locations[pos]);
                //table1.SetActive(true);
                break;
            case 1:
                SetChar(locations[pos]);
                //table2.SetActive(true);
                break;
        }
        currentPos = pos;
    }
    public void SetChar(Transform parent)
    {
        XRorig.position = parent.position;
        XRorig.rotation = parent.rotation;
    }
    public void PutWeight()
    {
        buttonsParent.SetActive(true);
    }
    public void ShowVectorsToggle()
    {

    }
    //IEnumerator Rot(Vector3 targetRotVec, float origSpeed = 20) //bool lookAt = false)
    //{
    //}
}
