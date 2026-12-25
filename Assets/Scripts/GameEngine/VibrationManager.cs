using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VibrationManager : MonoBehaviour {

    public static VibrationManager instance;

    void Awake()
    {
        instance = this;
    }

    public void Vibrate()
    {
        if(VibrationButton.vibrationEnabled)
        Handheld.Vibrate();
    }
}
