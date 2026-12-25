using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoalLine : MonoBehaviour
{

    SpriteRenderer sprite;
    public Color flashingColor = Color.green;
    public Color normalColor = Color.green;
    public float lineMovementTime = 0.75f;
    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
    }
    public void FadeLine()
    {
        StartCoroutine(FadeAnimation());
    }

    public void ConsumeLine()
    {
        StartCoroutine(ConsumeAnimation());
    }

    public void MoveLine(Vector3 whereToMove)
    {
        StartCoroutine(MoveAnimation(whereToMove));
    }

    IEnumerator FadeAnimation()
    {
        float lerper = 0;
        float lerperTime = 0.3f;
        Color targetColor = sprite.color;
        targetColor.a = 0;
        Color current = sprite.color;
        while (lerper <= 1)
        {

            lerper += Time.deltaTime / lerperTime;
            yield return new WaitForEndOfFrame();
            sprite.color = Color.Lerp(current, targetColor, lerper);
        }
   
        Destroy(gameObject);
    }

    IEnumerator MoveAnimation(Vector3 pos)
    {

        Vector3 position = transform.position;
        Vector3 target = pos;
            float lerper = 0;
            float lerpertime = lineMovementTime;
            while (lerper <= 1)
            {
                lerper += Time.deltaTime / lerpertime;
                transform.position = Vector3.Lerp(position, target, lerper);
                yield return new WaitForEndOfFrame();
            }        
    }

    IEnumerator ConsumeAnimation()
    {

        int flashes = 5;

        float FlashSeconds = 0.075f;

        while (flashes > 0)
        {
            sprite.color = flashingColor;
            yield return new WaitForSeconds(FlashSeconds);
            sprite.color = normalColor;
            yield return new WaitForSeconds(FlashSeconds);
            flashes--;
        }
        Destroy(gameObject);

    }




}
