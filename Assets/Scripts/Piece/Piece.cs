using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Piece : MonoBehaviour
{

    // handles the status of the piece,  his preview Graphics, and the effects
    public PieceRigidBody rigid;

    public enum Status
    {
        spawning, normal, movement, falling, locked
    }


    public Status status;

    public static Piece currentPiece; // the current piece is always a static instance


    public SpriteRenderer spriteRenderer;
    public Color currentColor;
    public bool getRandomColor = true;

    PieceEffects effects;

    private void Awake()
    {
        currentPiece = this;
        effects = gameObject.AddComponent<PieceEffects>();
        effects.SpawnEffect();

        GetRandomColor();
    }

    void GetRandomColor()
    {
        if (!getRandomColor) return;
        spriteRenderer.color = PiecesManager.list.GetRandomColor();
        currentColor = spriteRenderer.color;
    }


    public void TriggerFlashEffect()
    {
        effects.FlashEffect();
    }

    public void FadeAwayAndSpawn(bool spawnSpecial)
    {
        effects.FadeOut(spawnSpecial);
    }


    public void Rotate()
    {
        effects.Rotate();
    }



}
