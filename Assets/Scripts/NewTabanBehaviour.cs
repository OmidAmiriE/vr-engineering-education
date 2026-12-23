using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.XR.Interaction.Toolkit;
using System.Linq;
using UnityEngine.Playables;
using Unity.VisualScripting;

public class NewTabanBehaviour : MonoBehaviour
{
    //public WallBasketScript basketScript;
    public List<GameObject> boardButtons;
    public Transform rotatingBlackBoard, youCanControlSceneBoard , handWrittenBoard;
    public bool turnOnLineRenderR;
    public LineRenderer Rlinerender;
    public GameObject ballPrefab;
    public List<Transform> indicatorsForTheItems;
    public GameObject extrahandObj1, extrahandObj2;
    public Transform mainCam;
    public Transform faceSet;
    public bool won;
    //public LevelSpawner levelSpawner;
    public GameObject uiArrow;
    public Transform[] arrows;
    public Transform[] objs;
    public Transform[] hologramObjs;
    public Transform[] words;
    public Transform merry;
    public Transform grabAnchor;
    public Transform daddy;
    public XRSocketInteractor handSocket;
    private Vector3 merryV;
    private Quaternion merryR;
    public float lookAwayTimer;
    private float lookAwayTimerCounter;
    public Transform xrOrig;
    public Vector3 xrorigStart;
    public List<AnimationClip> animations;
    public Transform lvls;
    public Animator taban_Animator;
    public Behaviour currentBehaviour;
    public Transform locations;
    public GameObject powerButton;
    private bool hasStarted = false;
    private Vector3 _targetPos;
    private Quaternion _targetRot;
    private bool isMoving = false, isRotating = false;
    public List<Behaviour> behavioursToDo;
    public List<Behaviour> allBehaviours = new(10);
    public AudioSource taban_AudioSource;
    public VideoPlayer taban_FaceVidSource;
    public AnimationClip[] taban_AnimationClips;
    public AudioClip[] taban_AudioClips;
    public XRSimpleInteractable XRbutton;
    private AnimationClip taban_AnimationClip;
    private AudioClip taban_AudioClip;
    public bool followCam = false;
    public bool hologramOn = false;

    public XRSimpleInteractable clearButton;
    private BehaviourScript BS;
    public KnobScript timeKnob;
    public GameObject startButton;
    public Transform tabanAnchorRot, tabanAnchorUp;
    public BasketScript goal;
    public Transform gunOnRotatingPlankForIndicator;
    public TableScript rotatingTable, groundTable, LiftTable, upTable;
    public VectorsLive vectorIndi;



    private void Awake()
    {
        _targetPos = daddy.transform.position;
        xrorigStart = xrOrig.position;
        TurnOffFollowCam();
        TurnOffFollowCam();
        BS = BehaviourScript.GetBS();
        //merryV = merry.position;
        //merryR = merry.rotation;
        //for (int i = 0; i < wordSockets.Count; i++)
        //{
        //    wordSockets[i].selectEntered.AddListener(delegate { CheckSockets(); });
        //}
    }
    public void PlayTaban(AudioClip AC)
    {
        //Debug.Log("playing AUDIO: " + AC.name);
        taban_AudioSource.Stop();
        taban_AudioSource.clip = AC;
        taban_AudioSource.Play();
        taban_FaceVidSource.Stop();
        taban_FaceVidSource.Play();
        StartCoroutine(StopTabanFaceAfter(AC.length));

    }
    public void PlayTaban()
    {
        if (taban_AudioSource.clip == null) return;
        taban_AudioSource.Stop();
        taban_AudioSource.Play();
        taban_FaceVidSource.Stop();
        taban_FaceVidSource.Play();
        StartCoroutine(StopTabanFaceAfter(taban_AudioSource.clip.length));

    }
    private IEnumerator StopTabanFaceAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds + 1);
        if (taban_AudioSource.isPlaying)
        {
            StopTabanFaceAfter(2);
        }
        else
        {
            taban_FaceVidSource.Pause();
        }
    }
    //public void CheckSockets()
    //{
    //    for (int i = 0; i < wordSockets.Count; i++)
    //    {
    //        if (wordSocketsCorrect[i] != wordSockets[i].interactablesSelected.First().transform.gameObject) return;
    //    }
    //    won = true;
    //}
    private void Start()
    {
        //for (int i = 0; i < remainingLetters.Count; i++)
        //{
        //    remainingLetters[i].SetActive(false);
        //}
        allBehaviours = new List<Behaviour> {
            new Behaviour
            {
                time = 1f,
                name = "startup",
                animToPlay = "TabanProt_Startup",
                nextBehaviourID = "startup_wait",
                move = true,
                position = locations.Find("Start").position,
                rotation = locations.Find("Start").forward,
                speed = .6f,
                rotSpeed =5,
                audioClip = taban_AudioClips[0],
                funcsToRun = new List<Action>{TurnOffPowerButton,
                delegate{taban_FaceVidSource.enabled=true; } }
            },
            new Behaviour
            {
            time = 3,
            name = "startup_wait",
            funcsToRun = new List<Action>{ delegate { BS.ShowBlackBoard(0); } }
            } ,
            new Behaviour
            {
                time = 3,
                name = "ShowTutorial",
                audioClip = taban_AudioClips[1],
                funcsToRun = new List<Action> { delegate { BS.ClearBoards(); BS.ShowBlackBoard(1); BS.timeTutorial.SetActive(true); BS.TurnOnIndicator(timeKnob.transform); timeKnob.XRS.selectEntered.AddListener(delegate { CallBehaviour("WaitAfterTimeTutorial"); timeKnob.XRS.selectEntered.RemoveAllListeners(); }); } }

            }
        ,
            new Behaviour
            {
                time = 3,
                name = "WaitAfterTimeTutorial",
                audioClip = taban_AudioClips[2],
                funcsToRun = new List<Action> { delegate { BS.TurnOnIndicator(clearButton.transform, -clearButton.transform.right);  clearButton.selectEntered.AddListener(delegate { BS.timeTutorial.SetActive(false); BS.ClearBoards(); startButton.SetActive(true); startButton.GetComponent<XRSimpleInteractable>().selectEntered.AddListener( delegate { CallBehaviour("ExplainFirst"); startButton.SetActive(false); } );  clearButton.selectEntered.RemoveAllListeners(); CallBehaviour("WaitForStartingGame");  }); } }
            },
        new Behaviour
        {
            time = 3,
            name = "WaitForStartingGame",
                audioClip = taban_AudioClips[3],
            position = locations.Find("Table1").position,
            rotation = locations.Find("Table1").forward,
            speed = 4f,
            rotSpeed = 5,
            move = true,
            funcsToRun = new List<Action> { delegate { /* CallBehaviour(wait) */ } }
        },
        new Behaviour
        {
            time = 3,
            name = "ExplainFirst",
            audioClip = taban_AudioClips[4],
            position = locations.Find("Table1").position,
            rotation = locations.Find("Table1").right,
            speed = 4f,
            rotSpeed = 20,
            move = true,
            funcsToRun = new List<Action> { delegate {
                BS.TurnOffUnusedStuff();
                BS.objectsToControlLearnScenarioT1[8].SetActive(true);
                BS.objectsToControlLearnScenarioT1[9].SetActive(true);
                BS.objectsToControlLearnScenarioT1[5].SetActive(true);
                BS.objectsToControlLearnScenarioTRot[8].SetActive(true);
                BS.objectsToControlLearnScenarioTRot[9].SetActive(true);
                BS.objectsToControlLearnScenarioTRot[5].SetActive(true);
                BS.indicator.transform.localScale *= 1.75f;
                BS.TurnOnIndicator(BS.objectsToControlLearnScenarioTRot[9].transform, -BS.objectsToControlLearnScenarioTRot[9].transform.right);
                groundTable.buttonClicked.AddListener(x => IsButtonCalled(x,9,"TellToShoot"));
                //BS.objectsToControlLearnScenarioT1[9].GetComponent<XRSimpleInteractable>().selectEntered.AddListener(delegate{ CallBehaviour("TellToShoot");  });
                BS.TurnOnIndicator(groundTable.transform,_forward: -BS.objectsToControlLearnScenarioT1[9].transform.right , _positionGlobalOverride:BS.objectsToControlLearnScenarioT1[9].transform.position);
            }
            }
        },
        new Behaviour
        {
            time = 3,
            name = "TellToShoot",
            speed = 4f,
            rotSpeed = 5,
            audioClip = taban_AudioClips[5],
            funcsToRun = new List<Action> {
                delegate{
                    groundTable.buttonClicked.RemoveAllListeners();
                    daddy.SetParent(tabanAnchorRot);
                    StopAllCoroutines();
                    daddy.localPosition = Vector3.zero;
                    daddy.localRotation = Quaternion.identity;
                    uiArrow.SetActive(true);
                    goal.goal.AddListener(delegate { CallBehaviour("TellToMakeRot"); uiArrow.SetActive(false); goal.goal.RemoveAllListeners(); }); } }
        },
        new Behaviour
        {
            time = 3,
            name = "TellToMakeRot",
            audioClip = taban_AudioClips[6],
            speed = 4f,
            rotSpeed = 5,
            funcsToRun = new List<Action> {
            delegate{
                BS.objectsToControlLearnScenarioTRot[0].SetActive(true);
                BS.objectsToControlLearnScenarioT1[0].SetActive(true);
                BS.TurnOnIndicator(rotatingTable.transform,-BS.objectsToControlLearnScenarioTRot[0].transform.right, BS.objectsToControlLearnScenarioTRot[0].transform.position);
                rotatingTable.buttonClicked.AddListener(x => IsButtonCalled(x,0,"WaitingForFailure"));
            } }
        },
        new Behaviour
        {
            time = 3,
            name = "WaitingForFailure",
            audioClip = taban_AudioClips[7],
            speed = 4f,
            rotSpeed = 5,
            funcsToRun = new List<Action> {
            delegate{
                rotatingTable.buttonClicked.RemoveAllListeners();
                BS.objectsToControlLearnScenarioTRot[0].SetActive(true);
                BS.objectsToControlLearnScenarioT1[0].SetActive(true);
                uiArrow.SetActive(true);
                BS.Gun.GetComponent<GunScript>().shotFired.AddListener(delegate {CallBehaviour("ShowPathButton"); BS.Gun.GetComponent<GunScript>().shotFired.RemoveAllListeners(); goal.goal.AddListener(delegate{CallBehaviour("LetsGoUp_Before"); goal.goal.RemoveAllListeners();
                uiArrow.SetActive(false); }); });
            } }
        },
        new Behaviour
        {
            time = 3,
            name = "ShowPathButton",
            audioClip = taban_AudioClips[8],
            speed = 4f,
            rotSpeed = 5,
            funcsToRun = new List<Action> {
            delegate{
                BS.Gun.GetComponent<GunScript>().shotFired.RemoveAllListeners();
                BS.objectsToControlLearnScenarioTRot[12].SetActive(true);
                BS.TurnOnIndicator(rotatingTable.transform,-BS.objectsToControlLearnScenarioTRot[12].transform.right, BS.objectsToControlLearnScenarioTRot[12].transform.position);
                
            } }
        },
        new Behaviour
        {
            time = 3,
            audioClip = taban_AudioClips[9],
            name = "LetsGoUp_Before",
            speed = 4f,
            rotSpeed = 5,
            funcsToRun = new List<Action> {
            delegate{
                BS.objectsToControlLearnScenarioTRot[6].SetActive(true);
                BS.TurnOnIndicator(rotatingTable.transform,-BS.objectsToControlLearnScenarioTRot[6].transform.right, BS.objectsToControlLearnScenarioTRot[6].transform.position);
                rotatingTable.buttonClicked.AddListener(x => IsButtonCalled(x,6,"LetsGoUp"));
            } }
        },
        new Behaviour
        {
            time = 3,
            name = "LetsGoUp",
            audioClip = taban_AudioClips[10],
            speed = 4f,
            rotSpeed = 5,
            funcsToRun = new List<Action> {
            delegate{
                rotatingTable.buttonClicked.RemoveAllListeners();
                    daddy.SetParent(tabanAnchorUp);
                    daddy.localPosition = Vector3.zero;
                    daddy.localRotation = Quaternion.identity;
                BS.TurnOffUnusedStuff(true);
                BS.TurnOnIndicator(upTable.transform, -BS.objectsToControlLearnScenarioTUp[4].transform.right, BS.objectsToControlLearnScenarioTUp[4].transform.position);
                upTable.buttonClicked.AddListener(x => IsButtonCalled(x,4,"BringUpEq"));
            } }
        },
        new Behaviour
        {
            time = 5,
            name = "BringUpEq",
            audioClip = taban_AudioClips[11],
            speed = 4f,
            rotSpeed = 5,
            funcsToRun = new List<Action> {
            delegate{
                boardButtons[0].SetActive(true);
                boardButtons[0].GetComponent<XRSimpleInteractable>().selectEntered.AddListener(delegate{ CallBehaviour("ShowGlobalVelocityVec"); boardButtons[0].SetActive(false); });
                upTable.buttonClicked.RemoveAllListeners();
                BS.ShowBlackBoard(2);
                BS.ToggleVeil(true);
                BS.ToggleGrav(true);
                BS.ToggleRemoteLocalPath(true);
            } }
        },
        new Behaviour
        {
            time = 7,
            name = "ShowGlobalVelocityVec",
            audioClip = taban_AudioClips[12],
            speed = 4f,
            rotSpeed = 5,
            funcsToRun = new List<Action> {
            delegate{
                BS.ToggleRemoteLocalPath(false);
                boardButtons[1].SetActive(true);
                boardButtons[1].GetComponent<XRSimpleInteractable>().selectEntered.AddListener(delegate{ CallBehaviour("ShowViewer"); boardButtons[1].SetActive(false); });
                BS.blackBoardScenesParent.GetChild(2).parent = upTable.transform;

                BS.ShowTrailToggle(true);
                BS.TurnOnIndicator(rotatingBlackBoard,-rotatingBlackBoard.forward,indicatorsForTheItems[0].position);
                vectorIndi.TurnOffOn(true);
                vectorIndi.TurnAllOffExcept(vectorIndi.forwardGlobal);
            } }
        },
        new Behaviour
        {
            time = 7,
            name = "ShowViewer",
            speed = 4f,
            rotSpeed = 5,
            audioClip = taban_AudioClips[13],
            funcsToRun = new List<Action> {
            delegate{
                youCanControlSceneBoard.parent = upTable.transform;
                youCanControlSceneBoard.transform.position = rotatingBlackBoard.transform.position;
                youCanControlSceneBoard.transform.localPosition = rotatingBlackBoard.transform.localPosition + new Vector3(0,3,0);
                youCanControlSceneBoard.transform.localScale *=.75f;
                youCanControlSceneBoard.gameObject.SetActive(true);
                GameObject GxO = Instantiate(ballPrefab,BS.remoteGun.transform);
                Destroy(GxO .GetComponent<Rigidbody>());
                boardButtons[2].SetActive(true);
                boardButtons[2].GetComponent<XRSimpleInteractable>().selectEntered.AddListener(delegate{  Destroy(GxO); CallBehaviour("ShowR"); boardButtons[2].SetActive(false); });
                BS.TurnOnIndicator(rotatingBlackBoard,-rotatingBlackBoard.forward,indicatorsForTheItems[3].position);
                BS.TogglePlatformRotation(true);
                BS.ShowTrailToggle(false);
                BS.TurnOnIndicator(rotatingBlackBoard,-rotatingBlackBoard.forward,indicatorsForTheItems[1].position);
                vectorIndi.TurnOffOn(false);
            } }
        },
        new Behaviour
        {
            time = 7,
            name = "ShowR",
            audioClip = taban_AudioClips[14],
            speed = 4f,
            rotSpeed = 5,
            funcsToRun = new List<Action> {
            delegate{
                boardButtons[3].SetActive(true);
                boardButtons[3].GetComponent<XRSimpleInteractable>().selectEntered.AddListener(delegate{ CallBehaviour("ShowVrel"); boardButtons[3].SetActive(false); });
                BS.TurnOnIndicator(rotatingBlackBoard,-rotatingBlackBoard.forward,indicatorsForTheItems[3].position);
                Rlinerender.enabled = true;
                turnOnLineRenderR = true;
            } }
        },
        new Behaviour
        {
            time = 7,
            name = "ShowVrel",
            audioClip = taban_AudioClips[15],
            nextBehaviourID = "ShowNextBoardButton",
            speed = 4f,
            rotSpeed = 5,
            funcsToRun = new List<Action> {
            delegate{
                BS.TurnOnIndicator(rotatingBlackBoard,-rotatingBlackBoard.forward,indicatorsForTheItems[4].position);
                Rlinerender.enabled = false;
                turnOnLineRenderR = false;
                BS.ToggleRemoteLocalPath(true);
                vectorIndi.TurnOffOn(true);
                vectorIndi.TurnAllOffExcept(vectorIndi.relativeVel);
                vectorIndi.corriolisAccelVector.gameObject.SetActive(true);
                BS.ToggleRemoteLocalPath(true);
            } }
        },
        new Behaviour
        {
            time = 1,
            name = "ShowNextBoardButton",
            speed = 4f,
            rotSpeed = 5,
            funcsToRun = new List<Action> {
            delegate{
                boardButtons[4].SetActive(true);
                boardButtons[4].GetComponent<XRSimpleInteractable>().selectEntered.AddListener(delegate{ CallBehaviour("ShowNextBoard"); boardButtons[4].SetActive(false); });
            } }
        },
        new Behaviour
        {
            time = 3,
            name = "ShowNextBoard",
            speed = 4f,
            rotSpeed = 5,
            funcsToRun = new List<Action> {
            delegate{
                rotatingBlackBoard.gameObject.SetActive(false);
                handWrittenBoard.gameObject.SetActive(true);
                handWrittenBoard.parent = upTable.transform;
                handWrittenBoard.position = rotatingBlackBoard.position;
                handWrittenBoard.rotation = rotatingBlackBoard.rotation;
            } }
        }
        };
    /*
        new Behaviour
        {
            time = 3,
            name = "startup_go_to_POS",
            move = true,
            rotationLookAt = true,
            position = locations.Find("CreateNewLvlLocation").position,
            rotation = locations.Find("TableCenter").position,
            nextBehaviourID = "startup_laser",
            audioClip = taban_AudioClips[1],
            funcsToRun = new List<Action>{ TurnOffFollowCam }
        },
        new Behaviour
        {
            time = 3,
            name = "startup_laser",
            animToPlay = "TabanProt_CreateLvl",
            nextBehaviourID = "call_Lvl_0"

        },
        new Behaviour
        {
            name = "call_Lvl_0",
            callLvl = 2,
            nextBehaviourID = "Go_Behind_Objs",
            funcsToRun =  new List<Action>{ delegate { foreach (Transform Ts in objs) { Ts.GetComponent<XRGrabInteractable>().enabled = false; } } }
        },
        new Behaviour
        {
            time = 3,
            name = "Go_Behind_Objs",
            move = true,
            rotationLookAt = true,
            rotSpeed = 30,
            position = locations.Find("SelectObj").position,
            rotation = locations.Find("Chair").position,
            nextBehaviourID = "Enable_Arrow"
        },
        new Behaviour
        {
            time = 2,
            funcsToRun = new List<Action> { delegate { arrows[0].gameObject.SetActive(true);  objs[1].GetComponent<XRGrabInteractable>().enabled = true; objs[6].GetComponent<XRGrabInteractable>().enabled = true; objs[1].GetComponent<XRGrabInteractable>().selectEntered.AddListener(delegate { CallBehaviour(GetBehaviourIDByName("Ask_For_Word")); objs[1].GetComponent<XRGrabInteractable>().enabled = false; }); } },
            name = "Enable_Arrow",
        },
        new Behaviour
        {

            name = "Ask_For_Word",
            move = true,
            rotationLookAt = true,
            animToPlay = "TabanProt_Grab",
            funcsToRun = new List<Action>{delegate { arrows[0].gameObject.SetActive(false);
    correctGrabObj = objs[6].gameObject;
    grabAnchor.gameObject.SetActive(true); } },
            position = locations.Find("FloatAskForObj").position,
            rotation = locations.Find("Chair").position,
            audioClip = taban_AudioClips[2]
        },
        new Behaviour
        {

            name = "Cut_Word_Tutorial",
            animToPlay = "TabanProt_TutorialCutting",
            audioClip = taban_AudioClips[3]
        },
        new Behaviour
        {
            time = 2,
            name = "GoToStandby",
            position = locations.Find("FloatStandby").position,
            rotation = locations.Find("Chair").position,
            move = true,
            rotationLookAt = true,
            audioClip = taban_AudioClips[4],
            funcsToRun = new List<Action>{ delegate { grabAnchor.gameObject.SetActive(false); foreach (Transform Ts in objs) { Ts.GetComponent<XRGrabInteractable>().enabled = true; }; objs[1].GetComponent<XRGrabInteractable>().selectEntered.RemoveAllListeners(); objs[0].GetComponent<XRGrabInteractable>().selectEntered.AddListener(delegate { FirstCorrect(); }) ; objs[2].GetComponent<XRGrabInteractable>().selectEntered.AddListener(delegate { FirstCorrect(); }); } }
        },
        new Behaviour
        {

            name = "Help_With_Cutting",
            move = true,
            rotationLookAt = true,
            stopAllCoroutines = true,
            speed = 1.5f,
            animToPlay = "TabanProt_OfferKnife",
            position = locations.Find("FloatAskForObj").position,
            rotation = locations.Find("Chair").position,
            audioClip = taban_AudioClips[5],
            funcsToRun = new List<Action>{ delegate{ foreach (GameObject GO in remainingLettersOld) { GO.SetActive(true); } } }
        },
        new Behaviour
        {

            animToPlay = "TabanProt_Idle",
            name = "GoBack",
            move = true,
            rotationLookAt = true,
            position = locations.Find("FloatStandby").position,
            rotation = locations.Find("Chair").position,
            funcsToRun = new List<Action> { delegate { waitingToBeDone = true; } }
        },
        new Behaviour
        {
            time = 3,
            animToPlay = "TabanProt_HappySpin",
            name = "Won",
            move = true,
            rotationLookAt = true,
            position = locations.Find("FloatAskForObj").position,
            rotation = locations.Find("Chair").position,
            audioClip = taban_AudioClips[8],
            nextBehaviourID = "getBackKnife"
        },
        new Behaviour
        {
            time = 2,
            animToPlay = "TabanProt_KnifeReturn",
            name = "getBackKnife",
            move = true,
            rotationLookAt = true,
            position = locations.Find("FloatAskForObj").position,
            rotation = locations.Find("Chair").position,
            funcsToRun = new List<Action> { delegate { BringBackKnife(); } },
            audioClip = taban_AudioClips[10]
        }
    */




    taban_FaceVidSource.enabled = false;
        taban_Animator.Play("TabanProt_StartupBefore");
        XRbutton.selectEntered.AddListener(
            delegate
            {
                taban_AudioSource.Play();
                if (hasStarted == true) return;
                CallBehaviour(GetBehaviourIDByName("startup"));
                hasStarted = true;
                XRbutton.selectEntered.RemoveAllListeners();
            });

    }
    //public void BringBackKnife()
    //{
    //    actualKnife.GetComponent<XRGrabInteractable>().enabled = false;
    //    actualKnife.transform.parent = null;
    //    actualKnife.GetComponent<Rigidbody>().useGravity = false;
    //    actualKnife.AddComponent<ConstantForce>().force = (transform.position - xrOrig.position) * 5;
    //}
    //public void ReMaterializeKnife()
    //{
    //    actualKnife.SetActive(false);
    //    Lhand.GetComponent<MeshRenderer>().enabled = true;
    //    extrahandObj1.GetComponent<MeshRenderer>().enabled = true;
    //    extrahandObj2.GetComponent<MeshRenderer>().enabled = true;
    //    Lhand.SetActive(true);
    //}
    //public void FirstCorrect()
    //{
    //    if (firstCorrect) return;
    //    firstCorrect = true;
    //    CallBehaviour(GetBehaviourIDByName("Help_With_Cutting"));
    //}
    //public void FreeLetters()
    //{
    //    for (int i = 0; i < remainingLetters.Count; i++)
    //    {
    //        remainingLetters[i].SetActive(true);
    //        if (remainingLetters[i].activeSelf == false)
    //        {
    //            remainingLetters[i].transform.position = remainingLettersOld[i].transform.position;
    //            remainingLetters[i].transform.rotation = remainingLettersOld[i].transform.rotation;
    //        }
    //        remainingLettersOld[i].SetActive(false);
    //    }
    //}
    //public void ReleaseKnife()
    //{
    //    Lhand.GetComponent<MeshRenderer>().enabled = false;
    //    extrahandObj1.GetComponent<MeshRenderer>().enabled = false;
    //    extrahandObj2.GetComponent<MeshRenderer>().enabled = false;
    //    actualKnife.SetActive(true);
    //    actualKnife.transform.position = Lhand.transform.position;
    //    actualKnife.transform.rotation = Lhand.transform.rotation;
    //    actualKnife.GetComponent<XRGrabInteractable>().selectEntered.AddListener(delegate { actualKnife.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.None; CallBehaviour(GetBehaviourIDByName("GoBack")); });
    //
    //}
    private void Update()
    {
        if (turnOnLineRenderR)
        {
            Rlinerender.SetPosition(0, BS.remoteGun.transform.position);
            Rlinerender.SetPosition(1, BS.remoteGun.lastBulletShot.position);
        }
    }
    private void FixedUpdate()
    {
        //if (waitingToBeDone)
        //{
        //    for (int i = 6; i < 9; i++)
        //    {
        //        if (!objs[i].GetComponent<ObjectScript>().isDone) return;
        //    }
        //    if (!basketScript.CheckContainerPerMagnet())
        //    {
        //        return;
        //    }
        //    won = true;
        //    Debug.Log("WON");
        //    CallBehaviour(GetBehaviourIDByName("Won"));
        //    waitingToBeDone = false;
        //}
        //if (followCam)
        //{
        //    float angle = Vector3.SignedAngle(merry.forward, Vector3.ProjectOnPlane(mainCam.forward, Vector3.up), Vector3.up);
        //    if (angle > 20 || angle < -20)
        //    {
        //        lookAwayTimerCounter += Time.fixedDeltaTime;
        //        if (lookAwayTimer < lookAwayTimerCounter)
        //        {
        //            StartCoroutine(RotateAnim(mainCam.forward));
        //            lookAwayTimerCounter = -10;
        //            if (angle > 20)
        //                taban_Animator.Play("TabanProt_RotateCW");
        //            else
        //                taban_Animator.Play("TabanProt_RotateCCW");
        //        }
        //    }
        //    else
        //    {
        //        lookAwayTimerCounter = 0;
        //    }
        //}

    }
    public void IsButtonCalled(int a, int control, string nextBehaviour)
    {
        if (a == control)
            CallBehaviour(nextBehaviour);
    }
    [System.Serializable]
    public class Behaviour
    {
        public string name;
        public bool stopAllCoroutines = false;
        public bool rotationLookAt = false;
        public bool isDone = false;
        public bool move = false;
        //public int doneCondition = 0;
        public float time = 0;
        public Vector3 position;
        public Vector3 rotation;
        public float speed = 1;
        public float rotSpeed = 20;

        public GameObject objectToPickup;
        public AudioClip audioClip;
        public VideoClip faceVidClip;
        public string animToPlay;
        public string nextBehaviourID = null;
        public int callLvl = -1;
        public List<Action> funcsToRun;
        public Behaviour()
        {
            funcsToRun = new List<Action>();
        }
    }
    public void SetHologram(Transform obj)
    {

    }
    public void CreateLetter(string letter)
    {

    }
    public void CorrectObjGave()
    {
        CallBehaviour(GetBehaviourIDByName("Cut_Word_Tutorial"));
        objs[6].GetComponentInChildren<BoxCollider>().enabled = false;
        handSocket.showInteractableHoverMeshes = false;
    }
    public void TurnOnFollowCam()
    {
        followCam = true;
        merry.position = merryV;
        merry.rotation = merryR;
        Rot(new Vector3(0, 0, 0), 30, true);
        daddy.transform.parent = merry;
    }
    public void TurnOffFollowCam()
    {
        followCam = false;
        daddy.transform.parent = null;
    }
    public IEnumerator GrabObj(Transform obj)
    {
        taban_Animator.Play("TabanProt_Grab");
        float delay = 1;
        while (delay > 0)
        {
            delay -= Time.deltaTime;
            yield return null;
        }
        obj.parent = grabAnchor;
        obj.localPosition = Vector3.zero;
    }
    //public IEnumerator RotateAnim(Vector3 target) // + clockwise -antiClockwise
    //{
    //    float origSpeed = 60;
    //    Quaternion merryStart = merry.rotation;
    //    Quaternion targetQ = Quaternion.LookRotation(Vector3.ProjectOnPlane(target, Vector3.up), Vector3.up);
    //    float dist = Vector3.Angle(target, merry.forward);
    //    float distInv = 1 / dist;
    //    float i = 0;
    //    while (i <= dist)
    //    {
    //        i += origSpeed * Time.deltaTime;
    //        //Debug.Log("IM CALLED" + degreesElapsed + " / " + target + " : rot speed : " + rotAng);
    //        merry.rotation = Quaternion.Slerp(merryStart, targetQ, Mathf.SmoothStep(0.0f, 1.0f, i * distInv));
    //        yield return null;
    //    }
    //    merry.rotation = targetQ;
    //}
    IEnumerator Rot(Vector3 targetRotVec, float origSpeed = 20, bool lookAt = false)
    {
        if (origSpeed <= 0) yield break;
        isRotating = true;
        Quaternion targetRot;
        _targetRot = Quaternion.LookRotation(targetRotVec, Vector3.up);
        Vector3 origForward = daddy.transform.forward;
        float dist;
        //TurnOffFollowCam();
        if (!lookAt)
        {
            targetRot = Quaternion.FromToRotation(origForward, targetRotVec);
            dist = Vector3.Angle(origForward, targetRotVec);
            //Debug.Log(origForward + " " + targetRotVec  + " "+ dist);
        }
        else
        {
            if (isMoving == false)
            {
                targetRot = Quaternion.LookRotation(targetRotVec, Vector3.up);
            }
            else
            {
                targetRot = Quaternion.LookRotation(targetRotVec - _targetPos, Vector3.up);
            }
            dist = Vector3.Angle(origForward, targetRot.eulerAngles);
        }
        Quaternion origRot = daddy.transform.rotation;
        float distInv = 1 / dist;
        float i = 0;
        while (i <= dist)
        {
            i += origSpeed * Time.deltaTime;
            daddy.transform.rotation = Quaternion.Lerp(origRot, Quaternion.LookRotation(targetRotVec,Vector3.up), Mathf.SmoothStep(0.0f, 1.0f, i * distInv));
            //Debug.Log(" >> ORIG ROGT >" + origForward + " <> " + daddy.transform.forward + "<>  " + targetRotVec + "<<> " + locations.Find("Start").forward);
            yield return null;
        }
        isRotating = false;
        daddy.transform.rotation = _targetRot;
    }
    public Behaviour GetBehaviourIDByName(string name)
    {
        foreach (Behaviour beh in allBehaviours)
        {
            if (beh.name == name)
            {
                return beh;
            }
        }
        return null;
    }
    public void EnableLvl(int lvl)
    {
        for (int i = 0; i < lvls.childCount; i++)
        {
            if (i == lvl) continue;
            lvls.GetChild(i).gameObject.SetActive(false);
        }
        lvls.GetChild(lvl).gameObject.SetActive(true);
    }
    public void TurnOffPowerButton()
    {
        powerButton.SetActive(false);
    }
    public void CallBehaviour(string name)
    {
        CallBehaviour(GetBehaviourIDByName(name));
    }
    public void CallBehaviour(Behaviour behaviour)
    {
        Debug.Log("Calling behaviour: " + behaviour.name ?? "isNull");
        if (behaviour.stopAllCoroutines) StopAllCoroutines();
        if (behaviour.move)
        {
            StartCoroutine(Move(behaviour.position, behaviour.speed));
            //StartCoroutine(RotateAnim(-Vector3.forward));
            StartCoroutine(Rot(behaviour.rotation, origSpeed: behaviour.rotSpeed, lookAt: behaviour.rotationLookAt));
            //if (behaviour.doneCondition == 1)
            //{
            //    StartCoroutine(CheckIsMoving(behaviour));
            //}
        }
        if (behaviour.audioClip != null)
        {
            PlayTaban(behaviour.audioClip);
            //if (behaviour.doneCondition == 2)
            //{
            //    StartCoroutine(CheckAudioIsplaying(behaviour));
            //}
        }
        if (behaviour.faceVidClip != null)
        {
            taban_FaceVidSource.Stop();
            taban_FaceVidSource.clip = behaviour.faceVidClip;
            taban_FaceVidSource.Play();
            //if (behaviour.doneCondition == 3)
            //{
            //    StartCoroutine(CheckVideoIsplaying(behaviour));
            //}
        }
        if (behaviour.animToPlay != null)
        {
            taban_Animator.Play(behaviour.animToPlay);
            //if (behaviour.doneCondition == 4)
            //{
            //    //StartCoroutine(CheckAnimIsplaying(behaviour, taban_Animator.GetCurrentAnimatorClipInfo()));
            //}
        }
        if (behaviour.objectToPickup != null)
        {

        }
        if (behaviour.callLvl != -1)
        {
            EnableLvl(behaviour.callLvl);
        }
        if (behaviour.nextBehaviourID != null)
        {
            StartCoroutine(CheckTimeSinceStart(behaviour));
        }
        foreach (Action act in behaviour.funcsToRun)
        {
            act.Invoke();
        }
    }
    IEnumerator CheckTimeSinceStart(Behaviour beh)
    {
        float t = beh.time;
        do
        {
            t -= Time.deltaTime;
            yield return null;
        } while (t > 0);
        beh.isDone = true;
        if (beh.nextBehaviourID != null) CallBehaviour(GetBehaviourIDByName(beh.nextBehaviourID));
    }
    IEnumerator CheckIsMoving(Behaviour beh)
    {
        while (isMoving || isRotating)
        {
            yield return null;
        }
        beh.isDone = true;
        if (beh.nextBehaviourID != null) CallBehaviour(GetBehaviourIDByName(beh.nextBehaviourID));
    }
    IEnumerator CheckAudioIsplaying(Behaviour beh)
    {
        while (taban_AudioSource.isPlaying)
        {
            yield return null;
        }
        beh.isDone = true;
        if (beh.nextBehaviourID != null) CallBehaviour(GetBehaviourIDByName(beh.nextBehaviourID));
    }
    IEnumerator CheckVideoIsplaying(Behaviour beh)
    {
        while (taban_FaceVidSource.isPlaying)
        {
            yield return null;
        }
        beh.isDone = true;
        if (beh.nextBehaviourID != null) CallBehaviour(GetBehaviourIDByName(beh.nextBehaviourID));
    }
    IEnumerator CheckAnimIsplaying(Behaviour beh, float time)
    {
        float t = time;
        do
        {
            t -= Time.deltaTime;
            yield return null;
        } while (t > 0);
        beh.isDone = true;
        if (beh.nextBehaviourID != null) CallBehaviour(GetBehaviourIDByName(beh.nextBehaviourID));
    }








    IEnumerator Move(Vector3 targetPos, float origSpeed = 1)
    {
        if (origSpeed <= 0) yield break;
        //TurnOffFollowCam();
        _targetPos = targetPos;
        isMoving = true;
        Vector3 origPos = daddy.transform.position;
        float dist = Vector3.Magnitude(targetPos - daddy.transform.position);
        float distInv = 1 / dist;
        float i = 0;
        while (i <= dist)
        {

            i += origSpeed * Time.deltaTime;
            daddy.transform.position = Vector3.Lerp(origPos, targetPos, Mathf.SmoothStep(0.0f, 1.0f, i * distInv));
            yield return null;
        }

        isMoving = false;
        daddy.transform.position = _targetPos;
    }
}
