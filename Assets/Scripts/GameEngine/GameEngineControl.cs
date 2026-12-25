using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameEngineControl : MonoBehaviour
{

    public static GameEngineControl instance;
    ScoreAssigner scoreAssigner;

    private void Awake()
    {
        scoreAssigner = FindObjectOfType<ScoreAssigner>();
        instance = this;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) PiecesManager.spawner.Spawn();
        if (Input.GetKeyDown(KeyCode.M)) { ScoreHandler.instance.specialPoints += 10; }

    }


    public void OnPieceDrop()
    {
        if (GameOverController.instance.gameOver) return;

            PiecesManager.instance.DropCurrentPiece();
    }


    public void OnPieceLanded()
    {
        if (GameOverController.instance.gameOver) return;


        PiecesManager.tower.AddTowerPiece(Piece.currentPiece);  // add it to the tower

        Piece pieceToCheck = PiecesManager.tower.GetTopPiece(); // find the piece on top 


        // GET THE TOP OF THE SPRITE ( piece on top )
        Bounds theBounds = pieceToCheck.spriteRenderer.bounds;
        float angle = Mathf.Deg2Rad * pieceToCheck.transform.rotation.eulerAngles.z;
        Vector2 topBus = SpritePointChecker.returnWorldSpacePointFromSprite((Vector2)pieceToCheck.transform.position,
        new Vector2(pieceToCheck.transform.position.x, pieceToCheck.transform.position.y + theBounds.extents.y), angle);
        // ----------------------------

        LineIndicatorController.instance.CallUpdate(topBus, 0); // update the line based on the top of the piece

        scoreAssigner.AssignScoreOnPiece(); // check if landed normally or perfect

        PiecesManager.instance.LockCurrentPiece(); // lock the piece
    }




    public bool haveToSpawnSpecial = false;

    public void SpawnNew()
    {
        if (GameOverController.instance.gameOver) return;


        if (haveToSpawnSpecial == true)
        {
            haveToSpawnSpecial = false;
            BrickSpecialSpawner.instance.SpawnSpecial();
        }
        else
        {
            PiecesManager.spawner.Spawn();
        }
    }






}