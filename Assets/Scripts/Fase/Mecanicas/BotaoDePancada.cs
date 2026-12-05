using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class BotaoDePancada : MonoBehaviour
{
    public Gaveta[] portoes;
    public float tempoAberto = 4f;
    public Sprite spriteLevantado;
    public Sprite spriteAbaixado;
    public UnityEvent aoApertar;

    SpriteRenderer sr;
    bool apertado;

    void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
    }

#if UNITY_EDITOR
    void OnDrawGizmos()
    {
        if (portoes == null) return;
        Gizmos.color = new Color(1f, 0.85f, 0.2f);
        foreach (var g in portoes) if (g != null) Gizmos.DrawLine(transform.position, g.transform.position);
    }
#endif

    void OnTriggerStay2D(Collider2D outro)
    {
        if (apertado) return;
        var p = outro.GetComponent<ControleDoJogador>();
        if (p == null || p.Estado != EstadoDoJogador.PancadaNoChao || p.Velocidade.y > 0) return;
        StartCoroutine(Apertar());
    }

    IEnumerator Apertar()
    {
        apertado = true;
        sr.sprite = spriteAbaixado;
        GerenciadorDeAudio.Tocar("botao");
        CameraSegueJogador.Tremer(0.08f, 0.1f);
        foreach (var g in portoes) if (g) g.Abrir();
        if (aoApertar != null) aoApertar.Invoke();
        if (tempoAberto <= 0) yield break;

        // tique-taque acelerando até fechar
        float t = 0;
        while (t < tempoAberto)
        {
            float esquerda = tempoAberto - t;
            float passo = esquerda > 1.5f ? 0.5f : 0.2f;
            GerenciadorDeAudio.Tocar("tique", esquerda > 1.5f ? 1f : 1.3f, 0.6f);
            yield return new WaitForSeconds(passo);
            t += passo;
        }
        foreach (var g in portoes) if (g) g.Fechar();
        sr.sprite = spriteLevantado;
        apertado = false;
    }
}
