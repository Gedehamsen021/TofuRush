using System.Collections;
using UnityEngine;

public class AnimacaoDeSprite : MonoBehaviour
{
    public Sprite[] quadros;
    public float fps = 8f;
    SpriteRenderer sr;
    float desloc;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        desloc = Random.value * 10f;
    }

    void Update()
    {
        if (quadros == null || quadros.Length == 0 || sr == null) return;
        sr.sprite = quadros[(int)((Time.time + desloc) * fps) % quadros.Length];
    }
}
