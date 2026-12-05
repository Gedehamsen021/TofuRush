using System.Collections;
using UnityEngine;

public class Bolha : MonoBehaviour
{
    public float velocidadeDeSubida = 3.2f;
    public float direcionar = 3f;
    public float duracao = 3.5f;
    public float tempoDeRenascer = 2.5f;
    public Sprite spriteEstouro;
    public bool estouraNosEspinhos = true;

    SpriteRenderer sr;
    Collider2D col;
    Sprite normal;
    Vector3 casa;
    ControleDoJogador passageiro;
    float vidaUtil;
    bool ocupada;

    void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        normal = sr.sprite;
        casa = transform.position;
    }

    void Update()
    {
        if (passageiro == null && !ocupada)
            transform.position = casa + Vector3.up * Mathf.Sin(Time.time * 2f + casa.x) * 0.15f;
    }

    void FixedUpdate()
    {
        if (passageiro == null) return;
        float dt = Time.fixedDeltaTime;
        vidaUtil += dt;
        var pos = transform.position;
        pos.y += velocidadeDeSubida * dt;
        pos.x += passageiro.Entrada.MoverX * direcionar * dt;
        bool bloqueado = Physics2D.OverlapCircle(pos + Vector3.up * 0.2f, 0.45f, LayerMask.GetMask("Chao")) != null;
        if (!bloqueado) transform.position = pos;
        passageiro.MovimentoSegurado(transform.position + Vector3.down * 0.45f);

        float balancado = 1f + Mathf.Sin(vidaUtil * 9f) * 0.06f;
        sr.transform.localScale = new Vector3(balancado, 2f - balancado, 1);

        if (passageiro.Estado != EstadoDoJogador.Segurado) { passageiro = null; StartCoroutine(Estourar(false)); return; }
        // espinhos embaixo das plataformas finas
        if (estouraNosEspinhos && vidaUtil > 0.1f && Physics2D.Raycast(transform.position, Vector2.up, 0.15f, LayerMask.GetMask("PlataformaFina")).collider != null)
        {
            var p = passageiro; passageiro = null;
            p.Quicar(-2f, false);
            StartCoroutine(Estourar(true));
            return;
        }
        if (passageiro.Entrada.PuloGuardado)
        {
            var p = passageiro; passageiro = null;
            p.Entrada.GastarPulo();
            p.Quicar(11f, false);
            StartCoroutine(Estourar(true));
            return;
        }
        if (vidaUtil > duracao || (bloqueado && vidaUtil > 0.3f))
        {
            var p = passageiro; passageiro = null;
            p.Quicar(3f, false);
            StartCoroutine(Estourar(true));
        }
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (ocupada || passageiro != null) return;
        var p = outro.GetComponent<ControleDoJogador>();
        if (p == null || p.Estado == EstadoDoJogador.Morto || p.Estado == EstadoDoJogador.Segurado) return;
        passageiro = p;
        vidaUtil = 0;
        p.Segurar();
        GerenciadorDeAudio.Tocar("bolha");
    }

    IEnumerator Estourar(bool som)
    {
        ocupada = true;
        if (som) GerenciadorDeAudio.Tocar("estouro", Random.Range(0.9f, 1.15f));
        Efeitos.Anel(transform.position, new Color(0.8f, 0.95f, 1f, 0.8f));
        sr.sprite = spriteEstouro;
        sr.transform.localScale = Vector3.one;
        col.enabled = false;
        yield return new WaitForSeconds(0.12f);
        sr.enabled = false;
        yield return new WaitForSeconds(tempoDeRenascer);
        transform.position = casa;
        sr.sprite = normal;
        sr.enabled = true;
        col.enabled = true;
        ocupada = false;
    }
}
