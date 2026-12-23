using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;

public class TableScriptShip : MonoBehaviour
{
    public XRSimpleInteractable putDmg, showVectors, putWeight,  change_1, change_2, change_3;
    public UnityEvent<int> buttonClicked;
    private BehaviourScriptShip BS;
    private void Start()
    {
        BS = BehaviourScriptShip.GetBSShip();
        putDmg.selectEntered.AddListener(delegate { BS.PutDamage(); });
        showVectors.selectEntered.AddListener(delegate { BS.ShowVectorsToggle();  });
        putWeight.selectEntered.AddListener(delegate { BS.PutWeight();  });
        //change_1.selectEntered.AddListener(delegate { BS.GoToPos(0);});
        //change_2.selectEntered.AddListener(delegate { BS.GoToPos(1);});
        //change_3.selectEntered.AddListener(delegate { BS.GoToPos(2);});
    }
}
