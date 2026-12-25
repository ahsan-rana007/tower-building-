using UnityEngine;

public class GameEventsCollection : MonoBehaviour
{
    public static GameEventsCollection instance;

    // To call this script somewhere in any code, attach this script to a gameObject and
    // call it by using GameEventsCollection.instance.something();

    public GameObject gameCanvas;
    public GameObject goalPlacer;
    private void Awake()
    {
        instance = this;
        gameCanvas.SetActive(false);

    }

    public bool GameStarted;

    public void StartGame() // Call when you start the game ( imagine an ipotethical menu. When you click PLAY this event must be called )
    {
        GameStarted = true;
        Debug.Log("Game started!");

        gameCanvas.SetActive(true);
        goalPlacer.SetActive(true);
        PiecesManager.spawner.Spawn();


    }

    public void GetCoin(int val) // Call when you collect a coin
    {
        ScoreHandler.instance.specialPoints += val;
     //   SoundsManager.instance.PlayStarSound();
    }

    public void IncreaseScore(int val) // Call when you score
    {
        ScoreHandler.instance.score += val;
      //  SoundsManager.instance.PlayLandSound();
    }

    private bool dead;

    public void Death() // Call On Game Over
    {
        if (dead) return;

        dead = true;
        int val = (int)LineIndicatorController.instance.value;
        goalPlacer.SetActive(false);
        LineIndicatorController.instance.gameObject.SetActive(false);

        CameraFollow.instance.mode = CameraFollow.Mode.fullview;
        IncreaseScore(val);
        if (FlagManager.instance.ActivateFlag())
        {
            ObliusGameManager.instance.GameOver(2.25f);
        }
        else
        {
            ObliusGameManager.instance.GameOver(0.5f);
        }
    }
}