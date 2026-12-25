using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour {

    public static CameraFollow instance;
    Camera cam;
    float currentOffset;
    float startOffset;
    float maxOffset = 1f;
    public enum Mode
    {
        normal,fullview
    }
    public Mode mode;

    bool setValue = false;
    float storedHeight = 0;
    float targetOrthographicSize = 0;

    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        startOffset = transform.position.y - LineIndicatorController.instance.line.transform.position.y;
        currentOffset = startOffset;
        cam = GetComponent<Camera>();
    }

    private void Update()
    {
   
        if (mode == Mode.normal)
        {
            CalculateCameraOffsetFromStart();

            Vector3 target = LineIndicatorController.instance.line.transform.position;
            target.y += currentOffset; // the offset is the distance given from the camera to the line at the begin
            target.x = transform.position.x;
            target.z = transform.position.z;
            transform.position = Vector3.Lerp(transform.position, target, 1 * Time.deltaTime);
        }

        if (mode == Mode.fullview) // when it switch to full view it store some values and uses them to lerp for the full view of the tower
        {
            
            if (setValue == false)
            {
                storedHeight = transform.position.y;
                storedHeight = Mathf.Clamp(storedHeight, 0, Mathf.Infinity);
                targetOrthographicSize = cam.orthographicSize + (storedHeight/2);
                setValue = true;
            
            Vector3 pos = transform.position;
            Vector3 targetpos = transform.position;
            targetpos.y = storedHeight / 2;

                if (targetOrthographicSize > cam.orthographicSize)
                {
                    StartCoroutine(CameraFullViewAnimation(targetpos, targetOrthographicSize));
                }
            }
        }


    }

    IEnumerator CameraFullViewAnimation(Vector3 targetPos,float targetOrthographic)
    {
        float lerper = 0;
        float lerperTime = 2;
        Vector3 currentPos = transform.position;
        float currentOrthographic = cam.orthographicSize;
        while (lerper <= 1)
        {
            lerper += Time.deltaTime / lerperTime;

            transform.position = Vector3.Lerp(currentPos, targetPos, lerper);
            cam.orthographicSize = Mathf.Lerp(currentOrthographic, targetOrthographic, lerper);
            yield return new WaitForEndOfFrame();

        }
    }

    void CalculateCameraOffsetFromStart()
    {
        float distance = transform.position.y;
        float maxOffsetReachPoint = 1; // at this y position the offset reaches is maximum lerp
        distance = Mathf.Clamp(distance, -Mathf.Infinity, maxOffsetReachPoint);
        currentOffset = Mathf.Lerp(startOffset, maxOffset, distance / maxOffsetReachPoint);

    }

}
