using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PiecesMovement : MonoBehaviour {
    // let the pieces to move and get dropped when mouse released

        
    public float movementSpeed = 1;
    Vector3 targetPos;
    float screenHeight;
    private void Start()
    {
        screenHeight = Screen.height;

    }

    void Update()
    {

    if (Piece.currentPiece != null)
    {

        Vector3 mousepos = Input.mousePosition;
        float mpos = mousepos.y / screenHeight; // fix the error to the pause button placement

        if (mpos < 0.6f && PowerUpsGUI.instance.open == false) {
            if (Input.GetMouseButtonDown(0) && Piece.currentPiece.status == Piece.Status.normal)
            {
                PiecesManager.instance.EnablePieceMovement();
            }

            if (Piece.currentPiece.status == Piece.Status.movement)
            {
                Transform pieceTransform = Piece.currentPiece.transform;

                targetPos = pieceTransform.position;
                Vector3 currentPos = targetPos;



                if (Input.GetMouseButton(0)) // move the piece
                {
                    targetPos.x = Camera.main.ScreenToWorldPoint(Input.mousePosition).x;
                    pieceTransform.position = Vector3.MoveTowards(currentPos, targetPos, movementSpeed * Time.deltaTime);

                }
                if (Input.GetMouseButtonUp(0)) // drop the piece
                {
                    GameEngineControl.instance.OnPieceDrop();
                }

            }
        }
    }
}
}
