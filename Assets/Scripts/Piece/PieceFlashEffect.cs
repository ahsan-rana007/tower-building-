using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PieceFlashEffect : MonoBehaviour
{

    // this is the effect when the piece lands correctly
    // it basically clone its sprite and enlarge/fade it 

    public void TriggerEffect(SpriteRenderer sprite)
    {
        StartCoroutine(DoEffectRoutine(sprite));
    }

    IEnumerator DoEffectRoutine(SpriteRenderer sprite)
    {
        GameObject newObj = new GameObject();

        SpriteRenderer spriteRend = newObj.AddComponent<SpriteRenderer>();

        // clone
        newObj.transform.parent = sprite.transform.parent;
        newObj.transform.localScale = sprite.transform.localScale;
        newObj.transform.localPosition = sprite.transform.localPosition;
        spriteRend.sprite = sprite.sprite;

        // get colors (target current)
        Color startColor = sprite.color;
        Color halfFadeColor = Color.white; halfFadeColor.a = 0.75f;
        Color fadedColor = startColor; fadedColor.a = 0;

        spriteRend.color = halfFadeColor;

        // get scale (target current)
        Vector3 normalscale = newObj.transform.localScale;
        Vector3 doubleScale = normalscale * 2f;

        // finally lerp scale and color
        float lerper = 0;
        float lerperTime = 0.5f;
        while (lerper <= 1)
        {
            lerper += Time.deltaTime / lerperTime;

            newObj.transform.localScale = Vector3.Lerp(normalscale, doubleScale, lerper);
            spriteRend.color = Color.Lerp(halfFadeColor, fadedColor, lerper);

            yield return new WaitForEndOfFrame();
        }
        Destroy(newObj, 1);
        Destroy(this, 1);

    }
}
