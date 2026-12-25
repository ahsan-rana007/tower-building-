using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoalPlacer : MonoBehaviour {

    public static GoalPlacer instance;
    public GameObject linePrefab;
  
    public Vector2 lineNextPositionOffset = new Vector2(2.5f,4.5f);
    Vector3 linePosition;
    public Vector3 lastPosition = new Vector3();

[HideInInspector]public GoalLine line;
    bool firstSpawn = true;
    public GameObject goalParticleConfetti;

    private void Awake()
    {
        linePosition = lastPosition;
        instance = this;
    }

    private void Start()
    {
        TriggerGoal();
    }



  public void TriggerGoal()
    {
        RemoveOldLine();

        GameObject newline = (GameObject)Instantiate(linePrefab, lastPosition, Quaternion.identity);
        line = newline.GetComponent<GoalLine>();

        if (firstSpawn == false)
        {

            linePosition.y += Random.Range(lineNextPositionOffset.x,lineNextPositionOffset.y);
            lastPosition = linePosition;

            line.MoveLine(linePosition);

            GameObject confetti = (GameObject)Instantiate(goalParticleConfetti,line.transform.position,Quaternion.identity);
            Destroy(confetti, 3);

            VibrationManager.instance.Vibrate();


        } else{
            firstSpawn = false;
        }


    }

    void RemoveOldLine()
    {
        if (line == null) return;

        line.ConsumeLine();

    }

    private void OnDisable()
    {
        line.FadeLine();

    }
}
