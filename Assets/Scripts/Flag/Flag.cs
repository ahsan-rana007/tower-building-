using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Flag : MonoBehaviour {
     Rigidbody2D rigid;
    public TextMesh text;

    private void Awake()
    {

        rigid = gameObject.GetComponent<Rigidbody2D>();
    }
    private void Start()
    {
        rigid.AddForce(Vector2.up * 4, ForceMode2D.Impulse);

    }
    private void Update()
    {
        text.text = LineIndicatorController.instance.score;
    }
    public void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(rigid);
    }
}
