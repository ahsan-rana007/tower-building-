using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour {

    // create a stack of 2 pieces that will spawn when asked. Spawning remove the item from the top of the stack and lift the first one 

     List<Piece> spawnList = new List<Piece>();
    int listLenght = 2; // the lenght of the queue list

    private void Update()
    {
        FillList();

    }

    void FillList() // always fill the queue of spawn with items if it's empty
    {
        if (spawnList.Count < listLenght)
        {
            spawnList.Insert(0,PiecesManager.list.GetRandomPiece());

        }
     
    }

    public Piece returnNextPiece()
    {
        return spawnList[1];
    }


    public void Spawn() // create a new piece
    {
        if (GameOverController.instance.gameOver) return;


        float spawnOffset = 3;
        Vector3 spawnpos = Vector3.zero;
        Vector3 lastPiecePos = new Vector3(0,-spawnOffset,0);

        if (PiecesManager.tower.GetTopPiece() != null)
        {
            lastPiecePos = PiecesManager.tower.GetTopPiece().transform.position;
        }
   
        spawnpos.y += lastPiecePos.y + spawnOffset;

        GameObject newPiece = (GameObject)Instantiate(spawnList[listLenght-1].gameObject, spawnpos, Quaternion.identity);

        spawnList.Remove(spawnList[spawnList.Count - 1]);

    }


}
