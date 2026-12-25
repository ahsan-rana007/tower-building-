using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrickSpecialSpawner : MonoBehaviour {

    public static BrickSpecialSpawner instance;
    public SpecialBrick specialBrickPrefab;
     float spawnOffset = 4;
    private void Awake()
    {
        instance = this;
    }

  public void SpawnSpecial()
    {
        StartCoroutine(SpawnSpecialRoutine());

    }

    IEnumerator SpawnSpecialRoutine()
    {
        yield return new WaitForSeconds(0.5f);
        Piece lastTowerPiece = PiecesManager.tower.GetTopPiece();

        Vector3 spawnPosition = Vector3.zero;
        spawnPosition.y -= 2;
        if (lastTowerPiece != null)
        {
             spawnPosition = lastTowerPiece.transform.position;
        }
        spawnPosition.y += spawnOffset;

        GameObject brick = (GameObject)Instantiate(specialBrickPrefab.gameObject);
        brick.transform.position = spawnPosition;
    }


}
