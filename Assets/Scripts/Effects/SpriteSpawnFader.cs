using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpriteSpawnFader : MonoBehaviour {

    SpriteRenderer sprite;

    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        StartCoroutine(Fade());
    }


    IEnumerator Fade() {

        float lerper = 0;
        float lerpertime = 0.35f;
        Color current = sprite.color;
        Color target = current;target.a = 0;
        while (lerper <= 1)
        {
            lerper += Time.deltaTime / lerpertime;
            sprite.color = Color.Lerp(target, current, lerper);
            yield return new WaitForEndOfFrame();
        }

    }

}
