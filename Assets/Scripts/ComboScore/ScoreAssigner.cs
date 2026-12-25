using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreAssigner : MonoBehaviour {

    int currentCombo;
    public static ScoreAssigner instance;
    public bool maxCombo = false;

    private void Awake()
    {
        instance = this;
    }

    public void AssignScoreOnPiece() // check what score is based on the rotation of the dropped object
    {
        Vector3 pieceEuler = Piece.currentPiece.transform.eulerAngles;
        // if the z is less than one degree then you land perfectly
        float rot = pieceEuler.z;
        if (rot <= 1 || rot >= 358)
        {
            PerfectScore();
        }
        else
        {
            NormalScore();
        }

    }

    void PerfectScore()
    {
        Piece.currentPiece.TriggerFlashEffect();
        currentCombo++;
        if (currentCombo >= PerfectPlacementGUI.instance.perfectPlacements.Length-1)
        {
            maxCombo = true;
            GameEventsCollection.instance.GetCoin(1);

        }
        currentCombo = Mathf.Clamp(currentCombo, 0, PerfectPlacementGUI.instance.perfectPlacements.Length);
        
        PerfectPlacementGUI.instance.ShowPerfectPlacement(currentCombo-1);
        SoundsManager.instance.PlayComboSound(currentCombo - 1);
    }
    
    void NormalScore()
    {
        maxCombo = false;
           currentCombo = 0;
    }

}
