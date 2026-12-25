using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class PowerUpsGUI : MonoBehaviour {
    public static PowerUpsGUI instance;
    public GameObject powerUpsGUI;
    public GameObject BuyMode;

    public Text price1, price2, price3;
    public Text qty1, qty2, qty3;

    public bool open;
    public enum Mode
    {
        buy, use
    }

    public Mode mode;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        ClosePowerUpsGUI();

        qty1.text = PowerUpManager.instance.qty1.ToString();
        qty2.text = PowerUpManager.instance.qty2.ToString();
        qty3.text = PowerUpManager.instance.qty3.ToString();
    }


    private void Update()
    {
        open = powerUpsGUI.activeInHierarchy;

        if (ObliusGameManager.instance.gameState == ObliusGameManager.GameState.game)
        {
            mode = Mode.use;
            SetMode(true);
        }
        else
        {
            mode = Mode.buy;
            SetMode(false);
        }

        price1.text = PowerUpManager.instance.price1.ToString();
        price2.text = PowerUpManager.instance.price2.ToString();
        price3.text = PowerUpManager.instance.price3.ToString();





    }
    void SetMode(bool val)
    {
        BuyMode.SetActive(!val);
    }


    public void OpenPowerUpsGUI()
    {
        powerUpsGUI.SetActive(true);
    }


    public void ClosePowerUpsGUI()
    {
        powerUpsGUI.SetActive(false);
    }

    public void ClickPowerUP(int id)
    {
        if (mode == Mode.buy)
        {
            PowerUpManager.instance.BuyItem(id);
        }
        else {
            PowerUpManager.instance.UseItem(id);

        }

    }

}
