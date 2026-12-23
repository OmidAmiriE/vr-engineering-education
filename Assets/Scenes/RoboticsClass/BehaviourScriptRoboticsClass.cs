using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;
using static UnityEngine.Rendering.DebugUI;

public class BehaviourScriptRoboticsClass : MonoBehaviour
{
    // Start is called before the first frame update
    public bool showLocalPathOverride;
    public Rigidbody remoteGunDummy;
    public TMPro.TMP_Text lengthText1, lengthText2;
    public List<Transform> objectsOnOtherPlankSide;
    public List<Transform> objectsOnMainPlankSide;
    public float planktLength;
    public Transform plankWood;
    public GameObject indicator;
    private XRSimpleInteractable indicatorXRS;
    public GameObject timeTutorial;
    public Light veilButtonLight;
    public Light lightStart1, lightStart2, lightMain;
    public GameObject stuff;
    public static bool showTrail = false;
    private Transform ballsParent;
    public static List<GameObject> balls = new();
    public GunRack GRup, GRrot;
    public float plantTorque;
    public Vector3 defaultGrav;
    public GunScript remoteGun;
    public Transform Gun;
    public Rigidbody plankBody;
    public TMP_Text timeScale;
    public ConstantForce CF, CFup;
    public List<Transform> locations;
    private static float defaultFixedTime;
    public Transform XRorig;
    public GameObject rotatingTable, groundTable, LiftTable, rotatingMan, upTable;
    public Transform blackBoard;
    public Transform blackBoardScenesParent;
    private List<GameObject> blackBoardScenes = new();
    private List<List<Light>> onOffPositionLights = new();
    public List<Light> upLights, groundLights, liftLights, rotLights;
    //public Transform gunSocketUp, gunSocketRot;
    //public XRSocketInteractor gunSocketUpSOCK, gunSocketRotSOCK;
    public static bool showLocalPath = false;
    public bool shootRemoteGun;
    private bool grav = true, rot, trail, upRot, clockwise;
    public GameObject daddyObj;
    public List<List<GameObject>> objsToControlAll = new();
    public List<GameObject> objectsToControlLearnScenarioT1;
    public List<GameObject> objectsToControlLearnScenarioTRot;
    public List<GameObject> objectsToControlLearnScenarioTLift;
    public List<GameObject> objectsToControlLearnScenarioTUp;
    public int currentPos;
    
    void Awake()
    {

        TurnLightsToMain(false);
        balls.Clear();
        balls = new();
        indicatorXRS = indicator.GetComponent<XRSimpleInteractable>();
        Time.timeScale = 1;
        if (defaultFixedTime != 0)
        {
            Time.fixedDeltaTime = defaultFixedTime;
        }
        if(Physics.gravity == Vector3.zero)
        {
            Physics.gravity = new Vector3(0, -9.8f, 0);
        }
        showLocalPathOverride = true;
        plankBody.maxAngularVelocity = 30;
        CF = plankBody.gameObject.GetComponent<ConstantForce>();
        defaultFixedTime = Time.fixedDeltaTime;
        defaultGrav = Physics.gravity;
        plantTorque = CF.torque.y;
        planktLength = 7f;
        CFup.torque = CF.torque;
        showTrail = false;
    }
    public void LearnStart()
    {
        GoToPos(1);
        TurnLightsToMain();

    }
    public void TurnOffUnusedStuff(bool reverse = false)
    {
        for (int i = 0; i < objectsToControlLearnScenarioT1.Count; i++)
        {
            objectsToControlLearnScenarioT1[i].SetActive(reverse);
        }
        for (int i = 0; i < objectsToControlLearnScenarioTRot.Count; i++)
        {
            objectsToControlLearnScenarioTRot[i].SetActive(reverse);
        }
    }
    public void TurnOnIndicator(Transform parent, Vector3 _forward = default, Vector3 _positionGlobalOverride = default)
    {
        indicator.SetActive(true);
        indicator.transform.localRotation = parent.rotation;
        indicator.transform.SetParent(parent);
        indicator.transform.localPosition = Vector3.zero;
        if (_forward != default)
        {
            indicator.transform.forward = _forward;
        }
        if (_positionGlobalOverride != default)
        {
            indicator.transform.position = _positionGlobalOverride;
        }
    }
    public void TurnOffIndicator(bool instant)
    {
        if (!indicator.activeSelf) return;
        if (instant)
        {
            indicator.transform.SetParent(null);
            indicator.SetActive(false);
            return;
        }
        StartCoroutine(StartTurningOffIndicator());
    }
    public IEnumerator StartTurningOffIndicator()
    {
        yield return new WaitForSeconds(1f);
        if (indicatorXRS.isHovered)
        {
            indicator.transform.SetParent(null);
            indicator.SetActive(false);
        }
    }
    public void TurnLightsToMain(bool yes = true)
    {
        lightStart1.enabled = !yes;
        lightStart2.enabled = !yes;
        lightMain.enabled = yes;
    }
    public void DasteKhodam()
    {
        GoToPos(1); 
        daddyObj.SetActive(false);
        ClearBoards(); 
        TurnLightsToMain();
    }
    public void ShowBlackBoard(int num)
    {
        ClearBoards();
        blackBoardScenes[num].SetActive(true);
        blackBoardScenes[num].transform.position = blackBoard.transform.position;
        blackBoardScenes[num].transform.rotation = blackBoard.transform.rotation;
    }
    public void ClearBoards()
    {
        for (int i = 0; i < blackBoardScenes.Count; i++)
        {
            blackBoardScenes[i].SetActive(false);
        }
    }
    private void Start()
    {
        ballsParent = GameObject.FindGameObjectWithTag("BallsParent").transform;
        for (int i = 0; i < ballsParent.childCount; i++)
        {
            balls.Add(ballsParent.GetChild(i).gameObject);
            balls[i].SetActive(false);
        }
        for (int i = 0; i < blackBoardScenesParent.childCount; i++)
        {
            blackBoardScenes.Add(blackBoardScenesParent.GetChild(i).gameObject);
            blackBoardScenes[i].SetActive(false);
        }
        onOffPositionLights.Add(upLights);
        onOffPositionLights.Add(groundLights);
        onOffPositionLights.Add(liftLights);
        onOffPositionLights.Add(rotLights);

        objsToControlAll.Add(objectsToControlLearnScenarioTUp);
        objsToControlAll.Add(objectsToControlLearnScenarioT1);
        objsToControlAll.Add(objectsToControlLearnScenarioTLift);
        objsToControlAll.Add(objectsToControlLearnScenarioTRot);
        GoToPos(4);
    }
    public void ShowTrailToggle()
    {
        showTrail = !showTrail;
    }
    public void ShowTrailToggle(bool forceOn)
    {
            showTrail = forceOn;
            ToggleAllButtonLight(3, forceOn);
            return;
    }
    public void ToggleRemoteLocalPath(bool yes)
    {
        showLocalPathOverride = yes;
    }
    public static BehaviourScript GetBS()
    {
        return GameObject.FindGameObjectWithTag("SceneManager").GetComponent<BehaviourScript>();
    }
    // Update is called once per frame
    void Update()
    {
        //Debug.Log(plankBody.angularVelocity);
    }
    public void ToggleVeil()
    {
         stuff.SetActive(!stuff.activeSelf);
         veilButtonLight.GetComponent<LightToggle>().ToggleLight();
    }
    public void ToggleVeil(bool forceOn)
    {
        stuff.SetActive(!forceOn);
        veilButtonLight.GetComponent<LightToggle>().ToggleLight(forceOn);
    }
    private IEnumerator reinstallJoint()
    {
        yield return new WaitForFixedUpdate();
        Vector3 dirToCen = new Vector3(remoteGunDummy.position.x, 0, remoteGunDummy.position.z);
        remoteGun.RB.position = dirToCen.normalized * planktLength + new Vector3(0, 1.158f, 0);
        remoteGun.RB.rotation = remoteGunDummy.rotation;
        remoteGun.AddComponent<FixedJoint>().connectedBody = plankBody;
    }
    public void ChangePlankLength(float increment)
    {
        bool isItClamped = false;
        planktLength += increment;
        if(4 <= planktLength && planktLength <= 8) isItClamped = true;
        planktLength = Mathf.Clamp(planktLength, 4, 8f);
        if(!isItClamped) { return; }
        Vector3 dirToCen = new Vector3(remoteGunDummy.position.x, 0, remoteGunDummy.position.z) ;
        DestroyImmediate(remoteGun.GetComponent<FixedJoint>());
        remoteGun.RB.position = dirToCen.normalized * planktLength + new Vector3(0, 1.158f,0);
        remoteGun.RB.rotation = remoteGunDummy.rotation;
        //remoteGun.AddComponent<FixedJoint>().connectedBody = plankBody;
        StartCoroutine(reinstallJoint());
        plankWood.localScale = new Vector3(plankWood.localScale.x, plankWood.localScale.y, planktLength*2 + 1);
        foreach (Transform t in objectsOnMainPlankSide)
        {
            t.localPosition = new Vector3(t.localPosition.x , t.localPosition.y, t.localPosition.z - increment);
        }
        foreach (Transform t in objectsOnOtherPlankSide)
        {
            t.localPosition = new Vector3(t.localPosition.x , t.localPosition.y, t.localPosition.z + increment);
        }
        lengthText1.text = planktLength.ToString() + "m";
        lengthText2.text = planktLength.ToString() + "m";
    }
    public void ChangeSimulationSpeed(float increment)
    {
        Time.timeScale += increment;
        Time.timeScale = Mathf.Clamp(Time.timeScale,0.2f, 2f);
        Time.fixedDeltaTime = Time.timeScale * defaultFixedTime;
        timeScale.text =  String.Format("{0:0.0#}",Time.timeScale) + "x";
    }
    public void ChangeRotationSpeed(float increment)
    {
        plantTorque += increment;
        plantTorque = Mathf.Clamp(plantTorque, .25f, 6f);
        CF.torque = new Vector3(0,plantTorque * Mathf.Sign(CF.torque.y), 0);
        CFup.torque = CF.torque;
    }
    public void ToggleGrav(bool forceOff = false)
    {
        if(forceOff)
        {
            Physics.gravity = Vector3.zero;
            ToggleAllButtonLight(2, false);
            return;
        }
        if (Physics.gravity == Vector3.zero)
        {
            Physics.gravity = defaultGrav;
        }
        else
        {
            Physics.gravity = Vector3.zero;
        }


        
    }
    public void ToggleAllButtonLight(int index, bool yes)
    {

        for (int i = 0; i < objsToControlAll.Count; i++)
        {
            objsToControlAll[i][index].transform.GetChild(2).GetComponent<LightToggle>().ToggleLight(yes);
        }
    }
    public void ToggleRotation()
    {
        CF.enabled = !CF.enabled;
    }
    public void ResetLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void TogglePlatformRotation()
    {
        CFup.enabled = !CFup.enabled;
    }
    public void TogglePlatformRotation(bool forceOn)
    {
        CFup.enabled = forceOn;
        objectsToControlLearnScenarioTUp[12].transform.GetChild(2).GetComponent<LightToggle>().ToggleLight(forceOn);
    }
    public void CleanAllPartocles ()
    {
        remoteGun.StopAllCoroutines();
        Gun.GetComponent<GunScript>().StopAllCoroutines();
        for (int i = 0; i < balls.Count; i++)
        {
            if (balls[i].activeSelf)
            {
                Rigidbody RB = balls[i].GetComponent<Rigidbody>();
                RB.velocity = Vector3.zero;
                RB.angularVelocity = Vector3.zero;
                TrailRenderer TR = balls[i].GetComponentInChildren<TrailRenderer>(true);
                TR.Clear();
                foreach (ParticleSystem PS in balls[i].GetComponentsInChildren<ParticleSystem>(true))
                {
                    PS.Clear();
                    PS.Stop();
                }
                balls[i].SetActive(false);
            }
        }
    }
    public void GoToPos(int pos)
    {
        //if(gunSocketUpSOCK.hasSelection)
        //    gunSocketUpSOCK.EndManualInteraction();
        //if (gunSocketRotSOCK.hasSelection)
        //    gunSocketRotSOCK.EndManualInteraction();
        XRorig.SetParent(null, true);
        GRrot.Detach();
        GRup.Detach();
        upTable.SetActive(false);
        rotatingMan.SetActive(true);
        rotatingTable.SetActive(false);
        groundTable.SetActive(false);
        LiftTable.SetActive(false);
        TurnPathOn(false);
        onOffPositionLights.ForEach(x => x.ForEach(z => z.enabled = false));
        if (!(pos > 3)) { onOffPositionLights[pos].ForEach(z => z.enabled = true); }
        if (!(currentPos > 3))
        {
            ToggleAllButtonLight(0, objsToControlAll[currentPos][0].transform.GetChild(2).GetComponent<LightToggle>()._light.enabled);
            ToggleAllButtonLight(1, objsToControlAll[currentPos][1].transform.GetChild(2).GetComponent<LightToggle>()._light.enabled);
            ToggleAllButtonLight(2, objsToControlAll[currentPos][2].transform.GetChild(2).GetComponent<LightToggle>()._light.enabled);
            ToggleAllButtonLight(3, objsToControlAll[currentPos][3].transform.GetChild(2).GetComponent<LightToggle>()._light.enabled);
            ToggleAllButtonLight(4, objsToControlAll[currentPos][4].transform.GetChild(2).GetComponent<LightToggle>()._light.enabled);
            objsToControlAll[3][12].transform.GetChild(2).GetComponent<LightToggle>().ToggleLight(false);
        }
        switch (pos)
        {
            case 0:
                upTable.SetActive(true);
                XRorig.SetParent(locations[pos], true);
                SetChar(locations[pos]);
                ConnectGun(GRup);
                break;
            case 1:
                SetChar(locations[pos]);
                groundTable.SetActive(true);
                SetGun(locations[pos].GetChild(0));
                break;
            case 2:
                SetChar(locations[pos]);
                LiftTable.SetActive(true);
                SetGun(locations[pos].GetChild(0));
                break;
            case 3:
                rotatingMan.SetActive(false);
                rotatingTable.SetActive(true);
                XRorig.SetParent(locations[pos], true);
                SetChar(locations[pos]);
                ConnectGun(GRrot);
                break;
                case 4:

                SetChar(locations[pos]);
                break;
        }
        currentPos = pos;
        StartCoroutine(StopGun());
    }
    public IEnumerator StopGun()
    {
        yield return new WaitForEndOfFrame();
        Gun.GetComponent<Rigidbody>().velocity = Vector3.zero;
        Gun.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
    }
    public void TurnPathOn(bool yes)
    {
        showLocalPath = yes;
    }
    public void SetChar(Transform parent)
    {
        XRorig.position = parent.position;
        XRorig.rotation = parent.rotation;
    }
    public void SetGun(Transform parent)
    {
        Gun.GetComponent<Rigidbody>().velocity = Vector3.zero;
        Gun.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
        Gun.position = parent.position;
        Gun.rotation = parent.rotation;
    }
    public void RemoteGunTriggerToggle()
    {
        shootRemoteGun = !shootRemoteGun;
        if (shootRemoteGun)
        {
            StartCoroutine(ShootRemoteGun());
        }
    }
    public void ChangeRotDirection()
    {
        CF.torque = -CF.torque;
        CFup.torque = -CFup.torque;
    }
    public void ConnectGun(GunRack Gr)
    {
        Gr.Attach();
    }
    private IEnumerator ShootRemoteGun()
    {
        if (!shootRemoteGun)
        {
            yield break;
        }
        remoteGun.Shoot(true);
        yield return new WaitForSeconds(2);
        StartCoroutine(ShootRemoteGun());
    }
}
