using System.Collections;
using UnityEngine;

public class FacaQueCai : MonoBehaviour
{
    public float larguraDoGatilho = 1.2f;
    public float velocidadeDeQueda = 18f;
    Vector3 inicio;
    bool caindo;
    float tempoDoTremor;
    ControleDoJogador jogador;

    void Start()
    {
        inicio = transform.position;
        jogador = FindAnyObjectByType<ControleDoJogador>();
    }

    void Update()
    {
        if (jogador == null) return;
        if (!caindo && tempoDoTremor <= 0)
        {
            var d = jogador.transform.position - inicio;
            if (Mathf.Abs(d.x) < larguraDoGatilho && d.y < 0 && d.y > -12f) { tempoDoTremor = 0.3f; GerenciadorDeAudio.Tocar("faca", 1f, 0.6f); }
        }
        if (tempoDoTremor > 0)
        {
            tempoDoTremor -= Time.deltaTime;
            transform.position = inicio + new Vector3(Mathf.Sin(Time.time * 80f) * 0.06f, 0);
            if (tempoDoTremor <= 0) caindo = true;
        }
        if (caindo)
        {
            transform.position += Vector3.down * velocidadeDeQueda * Time.deltaTime;
            var acerto = Physics2D.Raycast(transform.position, Vector2.down, 0.4f, LayerMask.GetMask("Chao"));
            if (acerto.collider != null || transform.position.y < inicio.y - 30f)
            {
                Efeitos.Pedacos(transform.position, new Color(0.8f, 0.85f, 0.9f), 5);
                if (acerto.collider != null) GerenciadorDeAudio.Tocar("batida", 1.5f, 0.5f);
                StartCoroutine(Reset());
            }
        }
    }

    IEnumerator Reset()
    {
        caindo = false;
        var sr = GetComponentInChildren<SpriteRenderer>();
        var col = GetComponent<Collider2D>();
        sr.enabled = false; col.enabled = false;
        transform.position = inicio;
        yield return new WaitForSeconds(1.5f);
        sr.enabled = true; col.enabled = true;
    }
}
