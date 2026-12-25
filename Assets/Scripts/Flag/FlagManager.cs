using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlagManager : MonoBehaviour {

    public static FlagManager instance;

    public GameObject flag;
    private void Awake()
    {
        instance = this;
        flag.SetActive(false);
    }
    public bool ActivateFlag()
    {
        if (PiecesManager.tower.GetTopPiece() == null) return false;
        flag.transform.position = PiecesManager.tower.GetTopPiece().transform.position;
        flag.transform.position += Vector3.up * 3.5f;      
        flag.SetActive(true);
        return true;
    }
}
