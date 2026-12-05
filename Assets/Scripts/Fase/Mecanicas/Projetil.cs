using UnityEngine;

// projétil de chefe
[RequireComponent(typeof(Rigidbody2D))]
public class Projetil : MonoBehaviour
{
    public float duracao = 5f;
    public bool rola;
    public float velocidadeRolando = 9f;
    public int quiquesNaParede = 2;
    public int machPraQuebrar = 2;
    public bool quebraNoChao = true;
    public Color corDosPedacos = Color.white;
    public float giro = 360f;

    Rigidbody2D rb;
    float idade;
    int quiques;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Arremessar(Vector2 velocidadeInicial)
    {
        rb.linearVelocity = velocidadeInicial;
        if (rola) velocidadeRolando = Mathf.Abs(velocidadeRolando) * (velocidadeInicial.x < 0 ? -1 : 1);
    }

    void FixedUpdate()
    {
        idade += Time.fixedDeltaTime;
        if (idade > duracao) { Quebrar(); return; }
        if (!rola) { transform.Rotate(0, 0, giro * Time.fixedDeltaTime); return; }

        if (giro != 0) transform.Rotate(0, 0, -velocidadeRolando * 60f * Time.fixedDeltaTime);
        bool noChao = Physics2D.Raycast(transform.position, Vector2.down, 0.55f, LayerMask.GetMask("Chao")).collider != null;
        if (noChao) rb.linearVelocity = new Vector2(velocidadeRolando, rb.linearVelocity.y);
        var parede = Physics2D.Raycast(transform.position, Vector2.right * Mathf.Sign(velocidadeRolando), 0.55f, LayerMask.GetMask("Chao"));
        if (parede.collider != null)
        {
            if (++quiques > quiquesNaParede) { Quebrar(); return; }
            velocidadeRolando = -velocidadeRolando;
            GerenciadorDeAudio.Tocar("batida", 1.4f, 0.4f);
        }
    }

    void OnCollisionEnter2D(Collision2D c)
    {
        if (!rola && quebraNoChao && idade > 0.1f) Quebrar();
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        var p = outro.GetComponent<ControleDoJogador>();
        if (p == null) return;
        bool atacando = p.Estado == EstadoDoJogador.Mach || p.Estado == EstadoDoJogador.Deslize || p.Estado == EstadoDoJogador.PancadaNoChao;
        if (machPraQuebrar > 0 && atacando && (p.NivelMach >= machPraQuebrar || p.Estado == EstadoDoJogador.PancadaNoChao))
        {
            if (GerenciadorDaFase.Instancia != null) GerenciadorDaFase.Instancia.SomarPontos(50, transform.position);
            Quebrar();
            return;
        }
        p.LevarDano(transform.position);
    }

    public void Quebrar()
    {
        Efeitos.Pedacos(transform.position, corDosPedacos, 6);
        GerenciadorDeAudio.Tocar("quebra", 1.3f, 0.5f);
        Destroy(gameObject);
    }
}
