using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RemoteGunBulletSpeedKnobScript : KnobScript
{
    public TMPro.TMP_Text speedScale;
    private void Start()
    {
        SetUIText();
    }
    private void OnEnable()
    {
        SetUIText();
    }
    public override void OutputValue(float output)
    {
        GunScript.ChangeRemoteShootSpeed(Mathf.Sign(output) * 1f);
        SetUIText();
    }
    private void SetUIText()
    {
        speedScale.text = String.Format("{0:0#}", GunScript.remoteShootMultiplier);
    }
}
