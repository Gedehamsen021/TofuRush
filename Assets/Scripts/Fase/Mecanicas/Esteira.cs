using UnityEngine;

public class Esteira : MonoBehaviour
{
    public float velocidade = 4f;
    public Sprite[] quadros;
    public float fps = 10f;

    SpriteRenderer[] partes;

    void Awake()
    {
        partes = GetComponentsInChildren<SpriteRenderer>();
    }

    void Update()
    {
        if (quadros == null || quadros.Length == 0) return;
        int f = (int)(Time.time * fps * Mathf.Sign(velocidade)) % quadros.Length;
        if (f < 0) f += quadros.Length;
        foreach (var p in partes) p.sprite = quadros[f];
    }
}
