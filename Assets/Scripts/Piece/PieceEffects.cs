using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PieceEffects : MonoBehaviour
{
    Piece myPiece;
    Vector3 arrivingPosition;
    Object hitParticle;
    Object specialSparkHitParticle;

    private void Awake()
    {
        hitParticle = Resources.Load("PieceHitParticle");
        specialSparkHitParticle = Resources.Load("SparksHitParticle");

        arrivingPosition = transform.position;

        myPiece = GetComponent<Piece>();
    }
    public void SpawnEffect()
    {
        StartCoroutine(SpawnEffectRoutine());
    }
    public void FlashEffect()
    {
        PieceFlashEffect flashEffect = this.gameObject.AddComponent<PieceFlashEffect>();
        flashEffect.TriggerEffect(myPiece.spriteRenderer);
    }

    IEnumerator SpawnEffectRoutine()
    {
        Vector3 position = arrivingPosition + Vector3.up * 3;
        float lerper = 0;
        float lerpertime = 0.35f;
        while (lerper <= 1)
        {
            lerper += Time.deltaTime / lerpertime;
            transform.position = Vector3.Lerp(position, arrivingPosition, lerper);
            yield return new WaitForEndOfFrame();
        }

        PiecesManager.instance.NormalizePiece();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (myPiece.rigid.velocity.magnitude < 4) return;

            SoundsManager.instance.PlayHitSound();



        for (int i = 0; i < collision.contacts.Length; i++)
        {
            if (i >= 2) break;
            Object itemToUse = null;
            bool changeColor = false;

            if (Starmode.starmode)
            {
                itemToUse = specialSparkHitParticle;
            }
            else
            {
                changeColor = true;
                itemToUse = hitParticle;

            }

            GameObject newParticle = (GameObject)Instantiate(itemToUse, collision.contacts[i].point, Quaternion.identity);
            ParticleSystem particle = newParticle.GetComponent<ParticleSystem>();

            ParticleSystem.MainModule main = particle.main;

            if (changeColor) main.startColor = myPiece.currentColor;

            Destroy(newParticle, 1);
        }
    }

    public void FadeOut(bool spawnSpecial)
    {
        StartCoroutine(FadeRoutine(spawnSpecial));
    }

    IEnumerator FadeRoutine(bool spawnSpecial)
    {
        Color col = myPiece.spriteRenderer.color;
        Color alphaCol = col; alphaCol.a = 0;
        float lerper = 0;
        float lerperTime = 0.2f;
        while (lerper <= 1)
        {
            lerper += Time.deltaTime / lerperTime;
            myPiece.spriteRenderer.color = Color.Lerp(col, alphaCol, lerper);
            yield return new WaitForEndOfFrame();
        }

        Destroy(this.gameObject);

        if (spawnSpecial)
        {
            BrickSpecialSpawner.instance.SpawnSpecial();

        } else
        {
            GameEngineControl.instance.SpawnNew();
        }
    }

    public void Rotate()
    {
        StartCoroutine(Rotator());
    }
    IEnumerator Rotator()
    {
        float lerper = 0;
        float lerperTime = 0.3f;
        Vector3 euler = transform.eulerAngles;
        PieceShadow.current.sprite.enabled = false;
        while (lerper <= 1)
        {
            lerper += Time.deltaTime / lerperTime;
            Vector3 eulerAngles = transform.eulerAngles;
            eulerAngles.z = Mathf.LerpAngle(euler.z, euler.z-90, lerper);
            transform.eulerAngles = eulerAngles;
            yield return new WaitForEndOfFrame();
        }
    }
}
