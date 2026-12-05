using UnityEngine;

// base dos inimigos
[RequireComponent(typeof(Rigidbody2D))]
public abstract class InimigoBase : MonoBehaviour
{
    public int machPraDerrotar = 2;
    public bool pisavel = true;
    public bool perigoso = true;
    public int pontos = 100;
    public float distanciaAtiva = 22f;

    public bool EstaMorto { get; private set; }
    protected Rigidbody2D rb;
    protected Transform visual;
    protected int dir = -1;
    protected Transform jogador;
    protected Animator anim;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        visual = transform.Find("Visual");
        anim = GetComponentInChildren<Animator>();
    }

    protected virtual void Start()
    {
        var p = FindAnyObjectByType<ControleDoJogador>();
        if (p) jogador = p.transform;
    }

    protected bool Ativar()
    {
        if (jogador == null) return true;
        bool ligado = Mathf.Abs(jogador.position.x - transform.position.x) < distanciaAtiva;
        if (anim) anim.enabled = ligado;
        return ligado;
    }

    void FixedUpdate()
    {
        if (EstaMorto) return;
        if (!Ativar()) { if (rb.bodyType == RigidbodyType2D.Dynamic) rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); return; }
        Contar(Time.fixedDeltaTime);
        if (visual) visual.localScale = new Vector3(-dir, 1, 1);
    }

    protected abstract void Contar(float dt);

    protected bool EstaNoChao() =>
        Physics2D.Raycast((Vector2)transform.position + Vector2.up * 0.1f, Vector2.down, 0.2f, LayerMask.GetMask("Chao", "PlataformaFina")).collider != null;

    protected bool ParedeNaFrente() =>
        Physics2D.Raycast((Vector2)transform.position + Vector2.up * 0.4f, Vector2.right * dir, 0.55f, LayerMask.GetMask("Chao")).collider != null;

    protected bool BeiradaNaFrente() =>
        Physics2D.Raycast((Vector2)transform.position + new Vector2(dir * 0.5f, 0.2f), Vector2.down, 0.6f, LayerMask.GetMask("Chao", "PlataformaFina")).collider == null;

    public void Derrotar(Vector3 de)
    {
        if (EstaMorto) return;
        EstaMorto = true;
        foreach (var c in GetComponentsInChildren<Collider2D>()) c.enabled = false;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 4f;
        rb.freezeRotation = false;
        float lado = Mathf.Sign(transform.position.x - de.x);
        if (lado == 0) lado = 1;
        rb.linearVelocity = new Vector2(lado * 8f, 12f);
        rb.angularVelocity = -lado * 720f;
        if (anim) anim.enabled = false;
        var sr = GetComponentInChildren<SpriteRenderer>();
        if (sr) sr.sortingOrder = 30;
        if (GerenciadorDaFase.Instancia != null) GerenciadorDaFase.Instancia.SomarPontos(pontos, transform.position);
        GerenciadorDeAudio.Tocar("inimigo_morre", Random.Range(0.9f, 1.1f));
        Efeitos.Anel(transform.position + Vector3.up * 0.4f, Color.white);
        PausaDeImpacto.Fazer(0.05f);
        CameraSegueJogador.Tremer(0.1f, 0.1f);
        Destroy(gameObject, 1.5f);
    }
}
