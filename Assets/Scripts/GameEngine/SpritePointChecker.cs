using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpritePointChecker
{
    

    /* GET THE TOP/BOTTOM OF THE SPRITE - Usage
      
    Bounds theBounds = pieceToCheck.sprite.bounds;
    float angle = Mathf.Deg2Rad * pieceToCheck.transform.rotation.eulerAngles.z;

    Vector2 topBus = SpriteTools.returnWorldSpacePointFromSprite((Vector2)pieceToCheck.transform.position,
    new Vector2(pieceToCheck.transform.position.x, pieceToCheck.transform.position.y + theBounds.extents.y), angle);

    Vector2 bottomBus = SpriteTools.returnWorldSpacePointFromSprite((Vector2)pieceToCheck.transform.position,
    new Vector2(pieceToCheck.transform.position.x, pieceToCheck.transform.position.y - theBounds.extents.y), angle);

    
         ------------------------------*/


    //float angle: the angle of rotation (if any) for our sprite. 
    //Vector 2 pivot: the pivot from which the sprite is rotating (usually the transform)
    //Vector2 point: the point (using relative sprite x and y) that we wish to calculate. 
    public static Vector2 returnWorldSpacePointFromSprite(Vector2 pivot, Vector2 point, float angle = 0.0f)
    {

        return new Vector2((point.x - pivot.x) * Mathf.Cos(angle) - (point.y - pivot.y) * Mathf.Sin(angle) + pivot.x, (point.y - pivot.y) * Mathf.Cos(angle) + (point.x - pivot.x) * Mathf.Sin(angle) + pivot.y);
    }




}

