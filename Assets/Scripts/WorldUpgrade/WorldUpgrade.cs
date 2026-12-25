using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
[System.Serializable]
public class WorldUpgradePart
{
    public GameObject item;
    public int price;
    public WorldUpgradePart(GameObject go, int pr)
    {
        item = go;
        price = pr;
    }

}
public class WorldUpgrade : MonoBehaviour {
    public Text priceUpgradeText;
    public Button buttonUpgrade;
    public GameObject priceTextCompound;

    public WorldUpgradePart[] upgrades;
    public GameObject GUI;
    public CameraFollow CamFollowScript;
    public GameObject UpgradeCompletePrefab;
   
    private void Start()
    {
        for (int i = 0; i < upgrades.Length; i++)
        {
            if (i <= currentUpgrade) {
                upgrades[i].item.SetActive(true);
            } else
            {
                upgrades[i].item.SetActive(false);
            }

        }
    }

    private void LateUpdate()
    {


        if (currentUpgrade < upgrades.Length-1)
        {
            buttonUpgrade.interactable = true;
            priceTextCompound.SetActive(true);
            priceUpgradeText.text = upgrades[currentUpgrade+1].price.ToString();
        }
        else
        {
            priceTextCompound.SetActive(false);
            buttonUpgrade.interactable = false;
        }

    }

    public int currentUpgrade
    {
        get
        {
            return PlayerPrefs.GetInt("CurrentWorldUpgrade", 0);
        }
        set
        {
            PlayerPrefs.SetInt("CurrentWorldUpgrade", value);
        }
    }


    public void UnlockNewUpgrade()
    {
        if (currentUpgrade + 1 < upgrades.Length) // if the upgrade exist
        {
            if (ScoreHandler.instance.specialPoints >= upgrades[currentUpgrade + 1].price)
            {
                currentUpgrade++;
                ScoreHandler.instance.specialPoints-= upgrades[currentUpgrade].price;
                StartCoroutine(DoUpgradeAnimation());
                SoundsManager.instance.PlayMenuButtonSound();
            }
        }
    }


    IEnumerator DoUpgradeAnimation()
    {

        GUI.SetActive(false);
        if(CamFollowScript!=null)CamFollowScript.enabled= false;
        float lerper = 0;
        float lerperTime = 1f;
        Vector3 current = Camera.main.transform.position;
        Vector3 target = current;
        target.y = upgrades[currentUpgrade].item.transform.position.y;
        if (target.y > current.y)
        {
            while (lerper <= 1) // go up to the item
            {
                lerper += Time.deltaTime / lerperTime;
                Camera.main.transform.position = Vector3.Lerp(current, target, lerper);
                yield return new WaitForEndOfFrame();
            }
        }



        int blinks = 4;
        GameObject upgradeObj = upgrades[currentUpgrade].item;
      
        while (blinks > 0)
        { // blinks
            upgradeObj.SetActive(true);
            yield return new WaitForSeconds(0.25f);
            upgradeObj.SetActive(false);
            yield return new WaitForSeconds(0.25f);

            blinks--;
        }

        if (UpgradeCompletePrefab != null) // spawn the upgrade complete prefab
        {
            
            Vector3 pos = upgradeObj.transform.position;
            pos.x = 0;
            GameObject upgradeCompleteEffect = (GameObject)Instantiate(UpgradeCompletePrefab, pos, Quaternion.identity);
            Destroy(upgradeCompleteEffect, 3);
        }
        upgradeObj.SetActive(true);

        Handheld.Vibrate();

        yield return new WaitForSeconds(2); // wait

        lerper = 0;
         lerperTime = 1f;
        if (target.y > current.y)
        {
            while (lerper <= 1) // go back 
            {
                lerper += Time.deltaTime / lerperTime;
                Camera.main.transform.position = Vector3.Lerp(target, current, lerper);
                yield return new WaitForEndOfFrame();
            }
        }

        GUI.SetActive(true);
        if (CamFollowScript != null) CamFollowScript.enabled = true;


    }


}
