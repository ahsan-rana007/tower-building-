using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineIndicatorController : MonoBehaviour
{
    public static LineIndicatorController instance;
    public SpriteRenderer sprite;
    public SpriteRenderer line;
    public TextMesh number;
    public string score;
    float climbSpeed = 1;
    Vector3 targetPos;
    Vector3 currentPos;
    public float value;
    float startingYposition;

    public Animation lineFadeAnimation;

    public bool moving = false;

    bool initialized = false;

    private void Awake()
    {
        startingYposition = transform.position.y;

        Initialize(false); // hide the content of this line
        instance = this;
    }

    private void Update()
    {
        value = (Mathf.Abs(startingYposition)+line.transform.position.y) * 10;
        value--;
        if (value < 0 )value = 0;

        number.text = value.ToString("F0");
        score = number.text;
    }

    private void Initialize(bool val)
    {
        initialized = val;
        sprite.enabled = val;
        line.enabled = val;
        number.gameObject.SetActive(val);
    }

    public void CallUpdate(Vector3 pos, float offset=0)
    {
        if (initialized == false) Initialize(true);


        currentPos = transform.position;
        targetPos = currentPos;
        targetPos.y = pos.y + offset;

        if (!moving)
        {
            StartCoroutine(MoveRoutine());
        }
    }


    IEnumerator MoveRoutine()
    {
        moving = true;
        if (currentPos.y < targetPos.y - 0.1f)
        {
            lineFadeAnimation.Play();
        }
        float lerper = 0;
        float lerperTime = 0.35f;

        while (lerper <= 1)
        {
            lerper += Time.deltaTime / lerperTime;
            yield return new WaitForEndOfFrame();
            transform.position = Vector3.Lerp(currentPos, targetPos, lerper);
        }


        moving = false;     

        GameEngineControl.instance.SpawnNew();
    }



}
