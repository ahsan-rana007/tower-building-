using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class PerfectPlacementGUI : MonoBehaviour {
    public GameObject[] perfectPlacements;
   Vector3[] perfectPlacementsPositions;
    Animation[] perfectPlacementsAnimations;
    public static PerfectPlacementGUI instance;
    private void Awake()
    {
        instance = this;
        SetAll();
    }

  
    void SetAll()
    {
        perfectPlacementsPositions = new Vector3[perfectPlacements.Length];
        perfectPlacementsAnimations = new Animation[perfectPlacements.Length];

        for (int i = 0; i < perfectPlacements.Length; i++)

        {
            GameObject obj = perfectPlacements[i];
            perfectPlacementsPositions[i] = obj.transform.position;
            perfectPlacementsAnimations[i] = obj.GetComponent<Animation>();
            obj.SetActive(false);
        }
    }

    public void ShowPerfectPlacement(int val)
    {
        StartCoroutine(PerfectPlacementAnimation(val));
    }

    IEnumerator PerfectPlacementAnimation(int val) 

    {
        GameObject obj = perfectPlacements[val];
        Vector3 pos = perfectPlacementsPositions[val];
        Vector3 target = pos; target += Vector3.up *70;
        obj.SetActive(true);
        float lerper = 0;
        float lerperTime = 1f;

        perfectPlacementsAnimations[val].Play();

        while (lerper <= 1)
        {
            lerper += Time.deltaTime / lerperTime;
            obj.transform.position = Vector3.Lerp(pos, target, lerper);
            yield return new WaitForEndOfFrame();
        }

        obj.transform.position = pos;
        obj.SetActive(false);

    }



}
