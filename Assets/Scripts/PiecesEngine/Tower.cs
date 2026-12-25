using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour {

    // the list of the pieces inside the tower ( the pieces are now locked and wont move )
    Piece topPiece;
    List<Piece> towerPieces = new List<Piece>();

    public void AddTowerPiece(Piece newPiece) // add a piece into the tower
    {
        towerPieces.Add(newPiece);

        if (topPiece != null)
        {
            if (newPiece.transform.position.y > topPiece.transform.position.y)
            {
                topPiece = newPiece;
            }
        }
        else
        {
            topPiece = newPiece;

        }
    }

    public Piece GetLastPiece()
    {
        if (towerPieces.Count == 0) return null;
       return towerPieces[towerPieces.Count - 1];
    }

    public Piece GetTopPiece()
    {
        return topPiece;
    }

	public void ClearTower() // clear the entire tower list
    {
        towerPieces.Clear();
    }



}
