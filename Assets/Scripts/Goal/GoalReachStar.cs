using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoalReachStar : MonoBehaviour {

    public Animation goalGUIEffect;
    public static GoalReachStar instance;
    private void Awake()
    {
        instance = this;
    }
    public void TriggerGoalEffect()
    {
        goalGUIEffect.Play();
    }



}
