using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PieceShadow : MonoBehaviour {
    public static PieceShadow current;
    Piece myPiece;

    public SpriteRenderer sprite;
    float alphaValue;
    float fadeSpeed = 3;
    public bool overrideColorFromPiece = true;
    private void Awake()
    {
        myPiece = GetComponent<Piece>();
        current = this;
    }

    private void Start()
    {
        if (overrideColorFromPiece)
        {
            sprite.color = myPiece.spriteRenderer.color;
        }
    }

    void LateUpdate () {

        if (myPiece.status == Piece.Status.movement )
        {
            alphaValue += Time.deltaTime * fadeSpeed;
        }
        else
        {
            alphaValue -= Time.deltaTime * fadeSpeed;
        }

        alphaValue = Mathf.Clamp(alphaValue, 0, 1);

        Color col = sprite.color;
        col.a = alphaValue;
        sprite.color = col;
	}
}
