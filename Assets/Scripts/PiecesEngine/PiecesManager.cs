using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PiecesManager : MonoBehaviour {

    // hold references and change the status of current piece

    public static PiecesManager instance;

    public static PiecesList list;
    public static Tower tower;
    public static Spawner spawner;


    private void Awake()
    {
        instance = this;
        list = GetComponent<PiecesList>();
        tower = GetComponent<Tower>();
        spawner = GetComponent<Spawner>();

    }

    public void DropCurrentPiece()
    {
        Piece.currentPiece.status = Piece.Status.falling;
    }

    public void LockCurrentPiece()
    {
        Piece.currentPiece.status = Piece.Status.locked;
    }

    public void EnablePieceMovement()
    {
        Piece.currentPiece.status = Piece.Status.movement;
    }

    public void NormalizePiece()
    {
        Piece.currentPiece.status = Piece.Status.normal;

    }

}
