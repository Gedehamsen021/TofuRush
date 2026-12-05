using System.Collections;
using UnityEngine;

public class TorradeiraCanhao : MonoBehaviour
{
    [Header("Disparo (selecione a torradeira para ver a trajetória na Scene)")]
    public Vector2 direcao = new Vector2(1, 1);
    [Range(5f, 45f)] public float forca = 24f;
    [Range(0.1f, 3f)] public float pavio = 0.6f;
    public Sprite spriteParado;
    public Sprite spriteCarregado;

    SpriteRenderer sr;
    bool carregado;
    float espera;

    void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    void Update() { if (espera > 0) espera -= Time.deltaTime; }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (carregado || espera > 0) return;
        var p = outro.GetComponent<ControleDoJogador>();
        if (p == null || p.Estado == EstadoDoJogador.Morto) return;
        StartCoroutine(Disparar(p));
    }

    IEnumerator Disparar(ControleDoJogador p)
    {
        carregado = true;
        p.Segurar();
        sr.sprite = spriteCarregado;
        GerenciadorDeAudio.Tocar("botao", 0.7f);
        float t = 0;
        var visual = sr.transform;
        while (t < pavio && !(t > 0.12f && p.Entrada.PuloGuardado))
        {
            p.MovimentoSegurado(transform.position + Vector3.down * 0.4f);
            visual.localPosition = new Vector3(Mathf.Sin(t * 70f) * 0.05f, 0);
            t += Time.deltaTime;
            yield return null;
        }
        visual.localPosition = Vector3.zero;
        p.Entrada.GastarPulo();
        var dir = direcao.normalized;
        p.MovimentoSegurado(transform.position + (Vector3)dir * 0.6f + Vector3.down * 0.4f);
        p.Lancar(dir * forca, 3);
        GerenciadorDeAudio.Tocar("canhao");
        CameraSegueJogador.Tremer(0.15f, 0.15f);
        Efeitos.Anel(transform.position + (Vector3)dir * 0.5f, new Color(1f, 0.8f, 0.4f));
        Efeitos.Pedacos(transform.position + (Vector3)dir * 0.5f, new Color(0.9f, 0.6f, 0.3f), 6);
        sr.sprite = spriteParado;
        espera = 0.4f;
        carregado = false;
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        var dir = direcao.normalized;
        var inicio = transform.position + (Vector3)dir * 0.6f + Vector3.down * 0.4f;
        var v = dir * forca;
        float g = 48f, queda = 1.45f, mach3 = 19f;
        Vector3 pos = inicio;
        Gizmos.color = new Color(1f, 0.6f, 0.2f);
        for (int i = 0; i < 180; i++)
        {
            float dt = 1f / 60f;
            if (Mathf.Abs(v.x) > 1f) v.x = Mathf.MoveTowards(v.x, Mathf.Sign(v.x) * mach3, 45f * dt); // sai em Mach 3
            v.y -= g * (v.y < 0 ? queda : 1f) * dt;
            var proximo = pos + (Vector3)v * dt;
            Gizmos.DrawLine(pos, proximo);
            pos = proximo;
            if (pos.y < inicio.y - 8f) break;
        }
        UnityEditor.Handles.Label(inicio + Vector3.up * 1.2f, "tiro (aprox.)");
    }
#endif
}
