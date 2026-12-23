using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.XR.Interaction.Toolkit;
using System.Linq;
using UnityEngine.Playables;
using Unity.VisualScripting;
using UnityEngine.InputSystem.HID;
using UnityEngine.Experimental.GlobalIllumination;

public class NewTabanBehaviourRoboticsCLass : MonoBehaviour
{
    //public WallBasketScript basketScript;
    public Camera mainCameraSoc;
    public Animator camAnimator;
    public Light MainLight;
    public List<GameObject> Scenes;
    public BBScript BB;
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
    private LayerMask uiElementsMask;

    public XRSimpleInteractable clearButton;
    private BehaviourScript BS;
    public KnobScript timeKnob;
    public GameObject startButton;
    public Transform tabanAnchorRot, tabanAnchorUp;
    public BasketScript goal;
    public Transform gunOnRotatingPlankForIndicator;
    public TableScript rotatingTable, groundTable, LiftTable, upTable;
    public VectorsLive vectorIndi;
    public SelectEnterEventArgs selectEnterEvent;



    private void Awake()
    {
        _targetPos = daddy.transform.position;
        if (xrOrig != null)
        { xrorigStart = xrOrig.position; }
        TurnOffFollowCam();
        TurnOffFollowCam(); 
        uiElementsMask = LayerMask.GetMask("UIelements");
        //BS = BehaviourScript.GetBS();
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
        Application.targetFrameRate = 60;
        taban_FaceVidSource.enabled = false;
        taban_Animator.Play("TabanProt_StartupBefore");
        XRbutton.selectEntered.AddListener(
            delegate
            {
                taban_AudioSource.Play();
                if (hasStarted == true) return;
                XRbutton.selectEntered.RemoveAllListeners();
                CallBehaviour(GetBehaviourIDByName("startup"));
                hasStarted = true;
            });
        allBehaviours = new List<Behaviour>
        {
            new Behaviour
            {
                time = 1f,
                name = "startup",
                animToPlay = "TabanProt_Startup",
                nextBehaviourID = "startup_wait",
                move = true,
                position = locations.Find("Start").position,
                rotation = locations.Find("Start").forward,
                speed = .3f,
                rotSpeed =10,
                audioClip = taban_AudioClips[0],
                funcsToRun = new List<Action>{TurnOffPowerButton,
                delegate{taban_FaceVidSource.enabled=true; } }
            },
            new Behaviour
            {
            time = 3,
            name = "startup_wait",
                funcsToRun = new List<Action>{delegate{
                XRbutton.selectEntered.AddListener(delegate{XRbutton.selectEntered.RemoveAllListeners();
                CallBehaviour(GetBehaviourIDByName("startReading"));  });} }
            } ,
            new Behaviour
            {
                time = 3,
                name = "startReading",
                animToPlay = "ReadBook",
                move = true,
                position = locations.Find("NearBooks").position,
                rotation = locations.Find("NearBooks").forward,
                audioClip = taban_AudioClips[1],
                speed = 1f,
                rotSpeed =10,
                funcsToRun = new List<Action> { delegate { MainLight.intensity-=.8f;UnityEngine.RenderSettings.ambientIntensity =.5f; XRbutton.selectEntered.RemoveAllListeners();
                camAnimator.Play("Cam1"); XRbutton.selectEntered.AddListener(delegate{CallBehaviour(GetBehaviourIDByName("StartSlide2")); 
                  });} }

            },
            new Behaviour
            {
                time = 3,
                name = "StartSlide2",
                move = true,
                position = locations.Find("NearBooks2").position,
                rotation = locations.Find("NearBooks2").forward,
                audioClip = taban_AudioClips[2],
                speed = 1f,
                rotSpeed =10,
                funcsToRun = new List<Action> { delegate {camAnimator.Play("Cam2");XRbutton.selectEntered.RemoveAllListeners(); XRbutton.selectEntered.AddListener(delegate{CallBehaviour(GetBehaviourIDByName("StartSlide3"));XRbutton.selectEntered.RemoveAllListeners();
                 }); } }

            },
            new Behaviour
            {
                time = 3,
                name = "StartSlide3",
                move = true,
                position = locations.Find("NearBooks").position,
                rotation = locations.Find("NearBooks").forward,
                audioClip = taban_AudioClips[3],
                funcsToRun = new List<Action> { delegate { camAnimator.Play("Cam3"); } } ,
                speed = 1f,
                rotSpeed =10,
                nextBehaviourID = "startTabanTozih"
            

            },
            new Behaviour
            {
                time = 20,
                name = "startTabanTozih",
                funcsToRun = new List<Action> { delegate { BB.ShowTaban(); } },
                nextBehaviourID = "CloseBook"

            },
            new Behaviour
            {
                time = 10,
                name = "CloseBook",
                animToPlay = "closeBook",
                funcsToRun = new List<Action> { delegate { UnityEngine.RenderSettings.ambientIntensity = 1; MainLight.intensity += .7f; ;XRbutton.selectEntered.RemoveAllListeners(); } },
                nextBehaviourID = "goodbye",

            },
            new Behaviour
            {
                time = 3,
                name = "goodbye",
                animToPlay = "TabanProt_Wave",
                nextBehaviourID = "CloseApp"

            },
            new Behaviour
            {
                time = 3,
                name = "CloseApp",
                funcsToRun = new List<Action> { delegate { Application.Quit(); } }

            },
            /*
            new Behaviour
            {
                time = 3,
                name = "RunTheater",
                nextBehaviourID = "TheaterMode"

            },
            new Behaviour
            {
                time = 3,
                name = "TheaterMode",
                nextBehaviourID = "StartTheater",
                funcsToRun = new List<Action> { delegate { Scenes[0].SetActive(false); MainLight.enabled = false; }  }

            },
            new Behaviour
            {
                time = 3,
                name = "StartTheater",
                animToPlay = "RURU_Play",
                funcsToRun = new List<Action> { delegate { Scenes[1].SetActive(true); }  }

            }*/

        };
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
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, uiElementsMask))
            {
                hit.transform.gameObject.GetComponent<XRSimpleInteractable>().selectEntered.Invoke(selectEnterEvent);
            }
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
    public int GetBehaviourNumByName(string name) //unused
    {
        for (int i = 0; i < allBehaviours.Count; i++)
        {
            if (allBehaviours[i].name == name)
            {
                return i;
            }
        }
        return 0;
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
