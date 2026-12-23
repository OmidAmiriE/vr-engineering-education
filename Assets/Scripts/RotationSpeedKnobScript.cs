using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotationSpeedKnobScript : KnobScript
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
        BS.ChangeRotationSpeed(Mathf.Sign(output) * 0.25f);
        SetUIText();
    }
    private void SetUIText()
    {
        speedScale.text = String.Format("{0:0.0#}", BS.plantTorque);
    }
}
