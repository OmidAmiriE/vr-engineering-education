using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightToggle : MonoBehaviour
{
    public Light _light;
    private void Awake()
    {
        _light = GetComponent<Light>();
    }
    public void ToggleLight()
    {
        _light.enabled = !_light.enabled;
    }
    public void ToggleLight(bool onOffOverride)
    {
        _light.enabled = onOffOverride;
    }
}
