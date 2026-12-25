using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PiecesList : MonoBehaviour {
    
    // the list of the pieces to use

    public Piece[] items;
    public Color[] colors;
    public Piece specialPiece;
    int randomPieceProbability = 10;

    Color storedColor;



    public Piece GetRandomPiece()
    {
        int random = Random.Range(0, 100);
        if (random <= randomPieceProbability)
        {
            specialPiece = ShopHandler.instance.shopItemToUse.linkedPiece;
            return specialPiece;
        }
        else
        {
            return items[Random.Range(0, items.Length)];
        }
    }



    public Color GetRandomColor()
    {
        if (colors.Length < 3)
        {
            Debug.LogError("Colors are less than 3. This can lead some serious bugs. Returning color BLACK. Please add more colors in the list");
            return Color.black;
        }
        
        Color coltoReturn = colors[Random.Range(0, colors.Length)];

        while (coltoReturn == storedColor) // want to avoid duplicates
        {
            coltoReturn = colors[Random.Range(0, colors.Length)];
        }
        storedColor = coltoReturn;

        return coltoReturn;
    }

}
