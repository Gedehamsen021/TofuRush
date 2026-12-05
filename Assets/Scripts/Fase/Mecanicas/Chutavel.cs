using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Chutavel : MonoBehaviour
{
    public float velocidadeDoChute = 16f;
    public float alturaDoChute = 5f;
    public float duracao = 14f;

    Rigidbody2D rb;
    float idade, esperaDoChute;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        idade += Time.deltaTime;
        esperaDoChute -= Time.deltaTime;
        if (idade > duracao) { Efeitos.Pedacos(transform.position, new Color(1f, 0.3f, 0.2f), 5); Destroy(gameObject); }
    }

    void OnTriggerStay2D(Collider2D outro)
    {
        if (esperaDoChute > 0) return;
        var p = outro.GetComponent<ControleDoJogador>();
        if (p == null) return;
        if (p.Estado == EstadoDoJogador.PancadaNoChao)
            Chutar(new Vector2(p.Olhando * 4f, 14f));
        else if (p.Estado == EstadoDoJogador.Mach || p.Estado == EstadoDoJogador.Deslize || Mathf.Abs(p.Velocidade.x) > 3f)
        {
            float dir = Mathf.Abs(p.Velocidade.x) > 0.5f ? Mathf.Sign(p.Velocidade.x) : p.Olhando;
            Chutar(new Vector2(dir * Mathf.Max(velocidadeDoChute, Mathf.Abs(p.Velocidade.x) * 1.2f), alturaDoChute));
        }
    }

    void Chutar(Vector2 v)
    {
        esperaDoChute = 0.25f;
        rb.linearVelocity = v;
        rb.angularVelocity = -Mathf.Sign(v.x) * 720f;
        GerenciadorDeAudio.Tocar("chute");
        Efeitos.Anel(transform.position, Color.white);
    }
}
