using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameOverController : MonoBehaviour {
    float distanceForDeath = 5;
    public static GameOverController instance;
    public bool gameOver;
    void Awake()
    {
        instance = this;
    }
    void Update () {
        if (Piece.currentPiece == null || gameOver) return;

        float distToCamera = Camera.main.transform.position.y - Piece.currentPiece.transform.position.y;
        if (distToCamera >= distanceForDeath)
        {
            GameEventsCollection.instance.Death();
            gameOver = true;
        }

	}
}
