using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpManager : MonoBehaviour {
    public static PowerUpManager instance;
    public int price1, price2, price3;



    public int qty1
    {
        
        get
        {
            return PlayerPrefs.GetInt("pwrup_qty1", 3);
        }
        set
        {
            PlayerPrefs.SetInt("pwrup_qty1", value);
           PowerUpsGUI.instance.qty1.text = value.ToString();

        }
    }

    public int qty2
    {
        get
        {
            return PlayerPrefs.GetInt("pwrup_qty2", 3);
        }
        set
        {
            PlayerPrefs.SetInt("pwrup_qty2", value);
            PowerUpsGUI.instance.qty2.text = value.ToString();

        }
    }

    public int qty3
    {
        get
        {
            return PlayerPrefs.GetInt("pwrup_qty3", 3);
        }
        set
        {
            PlayerPrefs.SetInt("pwrup_qty3", value);
            PowerUpsGUI.instance.qty3.text = value.ToString();

        }
    }


    public void BuyItem(int val)
    {
        switch (val){
            case 1:
                if (ScoreHandler.instance.specialPoints >= price1)
                {
                    ScoreHandler.instance.specialPoints -= price1;
                    qty1++;
                }
                break;

            case 2:
                if (ScoreHandler.instance.specialPoints >= price2)
                {
                    ScoreHandler.instance.specialPoints -= price2;
                    qty2++;
                }
                break;

            case 3:
                if (ScoreHandler.instance.specialPoints >= price3)
                {
                    ScoreHandler.instance.specialPoints -= price3;
                    qty3++;
                }
                break;
        }
    }


    public void UseItem(int val)
    {
        switch (val)
        {
            case 1:
                if (qty1 > 0) { 
                    qty1--;
                    PowerupsEffects.instance.UsePower1();
                }
                break;

            case 2:
                if (qty2 > 0)
                {
                    qty2--;
                    PowerupsEffects.instance.UsePower2();

                }
                break;

            case 3:
                if (qty3 > 0)
                {
                    qty3--;
                    PowerupsEffects.instance.UsePower3();

                }
                break;
        }
        PowerUpsGUI.instance.ClosePowerUpsGUI();

    }


    private void Awake()
    {
        instance = this;
    }
}
