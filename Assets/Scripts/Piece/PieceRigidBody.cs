using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PieceRigidBody : MonoBehaviour {
    
    // handles the behaviour of the rigidbody of the piece
    // it unlocks/locks the rigidbody if the status changes and clamp the speed of the rigidbody

    Piece myPiece;

  public  Vector3 minFallSpeed = Vector3.down * 3;

    Rigidbody2D rigid;

   Piece.Status storedStatus;

    public Vector3 velocity;

    private void Awake()
    {
        myPiece = GetComponent<Piece>();
        rigid = GetComponent<Rigidbody2D>();
        rigid.mass = 2;
        rigid.bodyType = RigidbodyType2D.Kinematic;

    }

    void ReleaseRigidbody()
    {
        rigid.bodyType = RigidbodyType2D.Dynamic;
        rigid.velocity = minFallSpeed;
    }

    void LockRigidbody()
    {
        rigid.bodyType = RigidbodyType2D.Kinematic;
        Destroy(rigid);
        Destroy(this);
    }


    private void Update()
    {
        if (myPiece.status != storedStatus)
        {
            switch (myPiece.status)
            {
                case Piece.Status.falling:
                    ReleaseRigidbody();
                    break;

                case Piece.Status.locked:
                    LockRigidbody();
                    break;
            }
            storedStatus = myPiece.status;
        }
    }

    private void FixedUpdate()
    {
        velocity = rigid.velocity;

    }





}
