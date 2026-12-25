using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Starmode : MonoBehaviour {

    public ParticleSystem starsParticle;
    ParticleSystem.EmissionModule emission;
    ParticleSystem.MinMaxCurve emits;
    public static bool starmode;
    private void Start()
    {
        starsParticle.gameObject.SetActive(true);
        emission = starsParticle.emission;
        emits = emission.rateOverTime;
    }
    private void Update()
    {
        if (ScoreAssigner.instance.maxCombo &&
            (Piece.currentPiece.status == Piece.Status.movement ||
            Piece.currentPiece.status == Piece.Status.normal ||
            Piece.currentPiece.status == Piece.Status.falling))
        {
            starmode = true;
            emission.rateOverTime = emits;
            starsParticle.transform.position = Piece.currentPiece.transform.position;
        }
        else
        {
            starmode = false;
            emission.rateOverTime = 0;
        }
    }
}
