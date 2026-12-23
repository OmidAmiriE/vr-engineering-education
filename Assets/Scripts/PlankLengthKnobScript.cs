using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlankLengthKnobScript : KnobScript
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
        BS.ChangePlankLength(Mathf.Sign(output) * 0.5f);
        SetUIText();
    }
    private void SetUIText()
    {
        speedScale.text = String.Format("{0:0.0#}", BS.planktLength);
    }
}
