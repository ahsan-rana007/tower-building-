using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StandCheck : MonoBehaviour
{
    float standTimeToWait = 0.15f; // if the piece is stand for this seconds then you can check the score
    // check if the piece stops

    bool checkLock = false;

    private void Update()
    {
        if (Piece.currentPiece != null)
        {
            if (Piece.currentPiece.status == Piece.Status.falling && !checkLock)
            {
                StartCoroutine(CheckLock());
            }
        }
    }

    IEnumerator CheckLock()
    {
        checkLock = true;

        float timeToWaitStand = standTimeToWait;
        float velocityOffset = 0.0055f; // under this velocity it will count as standing
        while (timeToWaitStand > 0)
        {
  
            if (Piece.currentPiece.rigid.velocity.y >= -velocityOffset && Piece.currentPiece.rigid.velocity.y <= velocityOffset) // if the velocity is near 0 then you can start counting 
            {
                timeToWaitStand -= Time.deltaTime;
            }

            if (Piece.currentPiece == null)
            {
                break;
            }

            yield return new WaitForEndOfFrame();
        }

        if (Piece.currentPiece != null && Piece.currentPiece.status == Piece.Status.falling) // if still falling
        {
            ObjLanded();
        }

        if (Piece.currentPiece == null) // the obj is disappeared
        {
            ObjDestroyed();
        }

        checkLock = false;

    }

    void ObjLanded()
    {
        GameEngineControl.instance.OnPieceLanded();
    }

    void ObjDestroyed()
    {
        Debug.Log("current piece destroyed");
    }


}
