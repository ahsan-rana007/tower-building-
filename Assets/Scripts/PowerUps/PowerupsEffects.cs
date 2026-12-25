using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerupsEffects : MonoBehaviour {


    public static PowerupsEffects instance;
    private void Awake()
    {
        instance = this;
    }

    public void UsePower1()
    {
        Piece.currentPiece.FadeAwayAndSpawn(true);
    }
    public void UsePower2()
    {
        Piece.currentPiece.FadeAwayAndSpawn(false);

    }
    public void UsePower3()
    {
        Piece.currentPiece.Rotate();
    }

}
