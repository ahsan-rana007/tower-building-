using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoalSurpassController : MonoBehaviour {


	// Update is called once per frame
	void Update () {

        Transform line = LineIndicatorController.instance.line.transform;
        Transform goal = GoalPlacer.instance.line.transform;

        float lineControllerPosition = line.position.y;
        float goalPosition = goal.position.y;


        if (lineControllerPosition > goalPosition-0.1f && goal!=null && line!=null)
        {
            GameEngineControl.instance.haveToSpawnSpecial = true;
            GoalPlacer.instance.TriggerGoal();
            GoalReachStar.instance.TriggerGoalEffect();
            GameEventsCollection.instance.GetCoin(5);
        }
	}
}
