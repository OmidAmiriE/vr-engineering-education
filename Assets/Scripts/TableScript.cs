using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;

public class TableScript : MonoBehaviour
{
    public XRSimpleInteractable offOn, changeDir, shootRemote, change_Up, change_Ground, change_Lift, showTrail, change_Buckle, togglePlatformRot, togglePath, returnGun, gravityToggle;
    public Transform gunTransform, socket;
    public UnityEvent<int> buttonClicked;
    private BehaviourScript BS;
    public GunRack GR;
    private void Start()
    {
        BS = BehaviourScript.GetBS();
        offOn.selectEntered.AddListener(delegate { BS.ToggleRotation(); buttonClicked.Invoke(0); });
        changeDir.selectEntered.AddListener(delegate { BS.ChangeRotDirection(); buttonClicked.Invoke(1); });
        shootRemote.selectEntered.AddListener(delegate { BS.RemoteGunTriggerToggle(); buttonClicked.Invoke(4); });
        gravityToggle.selectEntered.AddListener(delegate { BS.ToggleGrav(); buttonClicked.Invoke(2); });
        change_Up.selectEntered.AddListener(delegate { BS.GoToPos(0); buttonClicked.Invoke(6); });
        change_Ground.selectEntered.AddListener(delegate { BS.GoToPos(1); buttonClicked.Invoke(8); });
        change_Lift.selectEntered.AddListener(delegate { BS.GoToPos(2); buttonClicked.Invoke(7); });
        change_Buckle.selectEntered.AddListener(delegate { BS.GoToPos(3); buttonClicked.Invoke(9); });
        showTrail.selectEntered.AddListener(delegate { BS.ShowTrailToggle(); buttonClicked.Invoke(3); });
        if(togglePlatformRot!= null)
        {
            togglePlatformRot.selectEntered.AddListener(delegate { BS.TogglePlatformRotation(); });
        }
        if (togglePath != null)
        {
            togglePath.selectEntered.AddListener(delegate { BS.TurnPathOn(!BehaviourScript.showLocalPath); });
        }
        if (returnGun != null)
        {
            returnGun.selectEntered.AddListener(delegate { GR.Attach(); });
        }
    }
}
