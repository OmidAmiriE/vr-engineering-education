using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeKnobScript : KnobScript
{
    public override void OutputValue(float output)
    {
            BS.ChangeSimulationSpeed(Mathf.Sign(output) * 0.2f);
    }
}
