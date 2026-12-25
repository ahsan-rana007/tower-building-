using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class PieceGUIPreview : MonoBehaviour {

    public Image previewImage;

    Sprite savedSprite;
    public Animation anim;
   
    private void Update()
    {
        if (Piece.currentPiece != null)
        {
            try
            {

                if (savedSprite != PiecesManager.spawner.returnNextPiece().spriteRenderer.sprite)
                {
                    savedSprite = PiecesManager.spawner.returnNextPiece().spriteRenderer.sprite;
                   StartCoroutine(DoAnimation());
                }
            }
            catch { }
        }
    }

IEnumerator DoAnimation()
    {
        anim.Play();
        yield return new WaitForSeconds(anim.clip.length/2);
        previewImage.sprite = PiecesManager.spawner.returnNextPiece().spriteRenderer.sprite;

    }




}
