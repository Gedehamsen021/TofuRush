using System.Collections;
using UnityEngine;

public abstract class ChefeBase : MonoBehaviour
{
    [Header("Chefe")]
    public string nomeDoChefe = "CHEFE";
    public int vidaMaxima = 3;
    public int pontosAoDerrotar = 5000;

    [Header("Arena")]
    public float arenaMinX = 2f;
    public float arenaMaxX = 38f;
    public float chaoY = 3f;

    [Header("Tiros")]
    public float alcanceDosTiros = 7f;

    public int Vida { get; protected set; }
    public bool Derrotado { get; private set; }

    protected ControleDoJogador jogador;
    protected SpriteRenderer corpo;
    protected bool comecou;
    float tempoDoPisca;
    float invuln;

    protected virtual void Awake()
    {
        Vida = vidaMaxima;
        corpo = GetComponentInChildren<SpriteRenderer>();
    }

    protected virtual void Start()
    {
        jogador = FindAnyObjectByType<ControleDoJogador>();
        GerenciadorDaFase.AoRenascer += AoJogadorRenascer;
        StartCoroutine(Introducao());
    }

    protected virtual void OnDestroy()
    {
        GerenciadorDaFase.AoRenascer -= AoJogadorRenascer;
    }

    IEnumerator Introducao()
    {
        if (BarraDoChefe.Instancia != null) BarraDoChefe.Instancia.Mostrar(nomeDoChefe, vidaMaxima);
        if (BarraDoChefe.Instancia != null) BarraDoChefe.Instancia.Definir(Vida);
        yield return new WaitForSeconds(1.4f);
        GerenciadorDeAudio.Tocar("chefe_ruge");
        CameraSegueJogador.Tremer(0.25f, 0.6f);
        yield return new WaitForSeconds(0.6f);
        comecou = true;
        StartCoroutine(Luta());
    }

    // a luta em si (cada chefe escreve a sua)
    protected abstract IEnumerator Luta();

    protected virtual void AoJogadorRenascer(Vector3 em) { }

    protected virtual void Update()
    {
        if (invuln > 0) invuln -= Time.deltaTime;
        if (tempoDoPisca > 0)
        {
            tempoDoPisca -= Time.deltaTime;
            bool ligado = Mathf.Repeat(tempoDoPisca * 20f, 1f) < 0.5f;
            foreach (var sr in GetComponentsInChildren<SpriteRenderer>()) sr.color = ligado ? new Color(1f, 0.55f, 0.55f) : Color.white;
            if (tempoDoPisca <= 0) foreach (var sr in GetComponentsInChildren<SpriteRenderer>()) sr.color = Color.white;
        }
    }

    // logo depois de apanhar o chefe não machuca
    protected bool ApanhouAgora => invuln > 0;

    protected bool JogadorVivo => jogador != null && jogador.Estado != EstadoDoJogador.Morto;
    protected float JogadorX => jogador != null ? jogador.transform.position.x : transform.position.x;
    protected float DirecaoDoJogador => JogadorX >= transform.position.x ? 1f : -1f;

    // dano no chefe
    public bool Acertar(int dano = 1, string mensagem = null, Vector3? em = null)
    {
        if (Derrotado || invuln > 0) return false;
        Vector3 pos = em ?? transform.position;
        Vida = Mathf.Max(0, Vida - dano);
        invuln = 0.6f;
        tempoDoPisca = 0.6f;
        GerenciadorDeAudio.Tocar("chefe_apanha");
        PausaDeImpacto.Fazer(0.12f);
        CameraSegueJogador.Tremer(0.3f, 0.3f);
        Efeitos.Anel(pos + Vector3.up, Color.white);
        if (BarraDoChefe.Instancia != null) BarraDoChefe.Instancia.Definir(Vida);
        if (GerenciadorDaFase.Instancia != null) GerenciadorDaFase.Instancia.SomarPontos(500, pos + Vector3.up * 2f, false);
        if (!string.IsNullOrEmpty(mensagem)) { if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem(mensagem, new Color(1f, 0.85f, 0.3f), 1.3f); }
        if (Vida <= 0)
        {
            Derrotado = true;
            StopAllCoroutines();
            StartCoroutine(SequenciaDeDerrota());
        }
        return true;
    }

    protected virtual IEnumerator SequenciaDeDerrota()
    {
        GerenciadorDeAudio.PararMusica();
        GerenciadorDeAudio.Tocar("chefe_morre");
        for (int i = 0; i < 8; i++)
        {
            var p = transform.position + new Vector3(Random.Range(-1.5f, 1.5f), Random.Range(0.3f, 2.5f));
            Efeitos.Pedacos(p, Color.white, 6);
            Efeitos.Anel(p, new Color(1f, 0.8f, 0.4f));
            CameraSegueJogador.Tremer(0.2f, 0.15f);
            yield return new WaitForSeconds(0.15f);
        }
        yield return Terminar();
    }

    protected IEnumerator Terminar()
    {
        if (BarraDoChefe.Instancia != null) BarraDoChefe.Instancia.Esconder();
        if (GerenciadorDaFase.Instancia != null) GerenciadorDaFase.Instancia.SomarPontos(pontosAoDerrotar, transform.position + Vector3.up * 2f, false);
        yield return new WaitForSeconds(0.8f);
        if (GerenciadorDaFase.Instancia != null) GerenciadorDaFase.Instancia.Concluir();
    }

    protected Projetil Atirar(Projetil prefab, Vector3 de, Vector2 velocidadeInicial)
    {
        if (prefab == null) return null;
        var p = Instantiate(prefab, de, Quaternion.identity);
        p.Arremessar(velocidadeInicial);
        return p;
    }

    // nao deixa o tiro ir mais longe que o alcance
    protected float PertoDeMim(float x)
    {
        return Mathf.Clamp(x, transform.position.x - alcanceDosTiros, transform.position.x + alcanceDosTiros);
    }

    protected static Vector2 ArcoAte(Vector3 de, Vector3 alvo, float tempo, float gravidade)
    {
        float vx = (alvo.x - de.x) / tempo;
        float vy = (alvo.y - de.y) / tempo + 0.5f * gravidade * tempo;
        return new Vector2(vx, vy);
    }
}
