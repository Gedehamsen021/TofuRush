using System.Collections;
using UnityEngine;

public class Perigo : MonoBehaviour
{
    public bool mataNaHora;
    public bool alterna;
    public float tempoLigado = 1.5f;
    public float tempoDesligado = 1.5f;
    public float desloc;
    public Sprite spriteLigado;
    public Sprite spriteDesligado;
    public bool EstaLigado { get; private set; } = true;

    SpriteRenderer sr;
    Collider2D col;

    void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    void Update()
    {
        if (!alterna) return;
        float ciclo = tempoLigado + tempoDesligado;
        float t = Mathf.Repeat(Time.time + desloc, ciclo);
        bool ligado = t < tempoLigado;
        // pisca antes de acender (aviso)
        bool aviso = !ligado && t > ciclo - 0.4f;
        if (ligado != EstaLigado) { EstaLigado = ligado; if (ligado && EstaVisivel()) GerenciadorDeAudio.Tocar("fogo", 1f, 0.35f); }
        if (sr != null)
        {
            sr.enabled = ligado || aviso;
            if (aviso) sr.color = new Color(1, 1, 1, Mathf.Repeat(Time.time * 12, 1) < 0.5f ? 0.4f : 0.15f);
            else sr.color = Color.white;
        }
    }

    bool EstaVisivel()
    {
        var cam = Camera.main;
        if (cam == null) return false;
        var v = cam.WorldToViewportPoint(transform.position);
        return v.x > -0.1f && v.x < 1.1f && v.y > -0.1f && v.y < 1.1f;
    }

    void OnTriggerStay2D(Collider2D outro)
    {
        if (!EstaLigado) return;
        var p = outro.GetComponent<ControleDoJogador>();
        if (p == null) return;
        if (mataNaHora) p.Matar();
        else p.LevarDano(transform.position);
    }
}
