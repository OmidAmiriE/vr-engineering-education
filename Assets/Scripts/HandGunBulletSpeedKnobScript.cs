using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandGunBulletSpeedKnobScript : KnobScript
{
    public TMPro.TMP_Text speedScale;
    private void Start()
    {
        SetUIText();
    }
    public override void OutputValue(float output)
    {
        GunScript.ChangeShootSpeed(Mathf.Sign(output) * 1f);
        SetUIText();
    }
    private void SetUIText()
    {
        speedScale.text = String.Format("{0:0#}", GunScript.shootMultiplier);
    }
}
