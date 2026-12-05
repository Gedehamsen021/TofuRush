using System.Collections;
using UnityEngine;

public class GerenciadorDaFase : MonoBehaviour
{
    public static GerenciadorDaFase Instancia { get; private set; }
    public static event System.Action<Vector3> AoRenascer;

    [Header("Fase")]
    public int indiceDaFase;
    public string tituloDaFase = "Fase";
    public string musica = "fase1";
    public float tempoIdeal = 120f;
    public float tempoDeFuga;
    public string mensagemDeFuga = "O CHEF CHEGOU! CORRA!";
    public int pontosMaximos = 1000;
    public Rect limites = new Rect(0, 0, 100, 30);

    [Header("Referências")]
    public ControleDoJogador jogador;
    public Transform pontoDeInicio;

    public int Pontos { get; private set; }
    public int Combo { get; private set; }
    public int ComboPendente { get; private set; }
    public float TempoDoCombo { get; private set; }
    public const float DuracaoDoCombo = 3f;
    public float TempoPassado { get; private set; }
    public float TempoDeFugaRestante { get; private set; }
    public bool[] Ingredientes { get; } = new bool[3];
    public bool Terminou { get; private set; }
    public int Vidas { get => GerenciadorDoJogo.Instancia.Vidas; private set => GerenciadorDoJogo.Instancia.Vidas = value; }

    Vector3 pontoDeControle;
    bool morreuPorDano;
    bool correndo;

    void Awake()
    {
        Instancia = this;
        GerenciadorDoJogo.Instancia.GarantirIndiceDaFase(indiceDaFase);
        if (GerenciadorDoJogo.Instancia.Vidas <= 0) GerenciadorDoJogo.Instancia.Vidas = GerenciadorDoJogo.VidasIniciais;
    }

    void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
        Time.timeScale = 1f;
    }

    void Start()
    {
        if (jogador == null) jogador = FindAnyObjectByType<ControleDoJogador>();
        pontoDeControle = pontoDeInicio != null ? pontoDeInicio.position : jogador.transform.position;
        TempoDeFugaRestante = tempoDeFuga;
        GerenciadorDeAudio.TocarMusica(musica);
        GerenciadorDeAudio.DefinirTomDaMusica(1f);
        StartCoroutine(IntroBanner());
    }

    IEnumerator IntroBanner()
    {
        jogador.DefinirEntradaAtiva(false);
        string codigo = GerenciadorDoJogo.Codigo(indiceDaFase);
        if (HUD.Instancia != null) HUD.Instancia.MostrarFaixa(GerenciadorDoJogo.EhChefe(indiceDaFase) ? $"CHEFE {codigo}" : $"FASE {codigo}", tituloDaFase.ToUpper(), 1.6f);
        yield return new WaitForSeconds(1.0f);
        jogador.DefinirEntradaAtiva(true);
        correndo = true;
        if (tempoDeFuga > 0) { if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem(mensagemDeFuga, new Color(1f, 0.35f, 0.3f), 2.5f); }
    }

    void Update()
    {
        if (Terminou || !correndo) return;
        TempoPassado += Time.deltaTime;

        if (TempoDoCombo > 0)
        {
            TempoDoCombo -= Time.deltaTime;
            if (TempoDoCombo <= 0) FimDoCombo();
        }

        if (tempoDeFuga > 0 && jogador.Estado != EstadoDoJogador.Morto)
        {
            TempoDeFugaRestante -= Time.deltaTime;
            GerenciadorDeAudio.DefinirTomDaMusica(TempoDeFugaRestante < 20f ? 1.15f : 1f);
            if (TempoDeFugaRestante <= 0)
            {
                TempoDeFugaRestante = 0;
                Vidas = 0;
                morreuPorDano = true;
                jogador.Matar();
            }
        }

        if (jogador.transform.position.y < limites.yMin - 3f && jogador.Estado != EstadoDoJogador.Morto)
            jogador.Matar();
    }

    public void SomarPontos(int pontosGanhos, Vector3 em, bool contaProCombo = true)
    {
        if (Terminou) return;
        if (contaProCombo)
        {
            Combo++;
            int mult = MultiplicadorDoCombo;
            ComboPendente += pontosGanhos * mult;
            TempoDoCombo = DuracaoDoCombo;
            Efeitos.TextoFlutuante(em + Vector3.up * 0.5f, mult > 1 ? $"{pontosGanhos}x{mult}" : pontosGanhos.ToString(), mult > 1 ? new Color(1f, 0.8f, 0.3f) : Color.white);
        }
        else
        {
            Pontos += pontosGanhos;
            Efeitos.TextoFlutuante(em + Vector3.up * 0.5f, pontosGanhos.ToString(), Color.white);
        }
    }

    public int MultiplicadorDoCombo => Mathf.Clamp(1 + Combo / 10, 1, 5);

    void FimDoCombo()
    {
        if (Combo >= 10)
        {
            if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem($"COMBO x{Combo}!", new Color(1f, 0.8f, 0.3f), 1.5f);
            GerenciadorDeAudio.Tocar("fim_do_combo");
        }
        Pontos += ComboPendente;
        ComboPendente = 0;
        Combo = 0;
        TempoDoCombo = 0;
    }

    public void PegarIngrediente(int indice, Vector3 em)
    {
        if (indice >= 0 && indice < 3) Ingredientes[indice] = true;
        SomarPontos(1000, em);
        if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem(NomeDoIngrediente(indice) + "!", new Color(0.6f, 1f, 0.5f), 1.5f);
    }

    public static string NomeDoIngrediente(int i)
    {
        return i == 0 ? "CEBOLINHA" : i == 1 ? "GENGIBRE" : "GERGELIM";
    }

    public void GanharVida(Vector3 em)
    {
        Vidas = Mathf.Min(Vidas + 1, GerenciadorDoJogo.VidasMaximas);
        Efeitos.TextoFlutuante(em + Vector3.up * 0.5f, "+1 VIDA", new Color(1f, 0.4f, 0.5f));
    }

    public void DefinirPontoDeControle(Vector3 pos)
    {
        pontoDeControle = pos;
        if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("CHECKPOINT!", new Color(0.5f, 0.9f, 1f), 1.2f);
    }

    public void JogadorApanhou()
    {
        if (Combo > 0) FimDoCombo();
        Vidas = Mathf.Max(0, Vidas - 1);
        if (Vidas <= 0)
        {
            morreuPorDano = true;
            jogador.Matar();
        }
    }

    public void JogadorMorreu()
    {
        if (Combo > 0) FimDoCombo();
        if (!morreuPorDano) Vidas = Mathf.Max(0, Vidas - 1);
        morreuPorDano = false;
        StartCoroutine(Vidas > 0 ? RotinaDeRenascer() : RotinaDeFimDeJogo());
    }

    IEnumerator RotinaDeRenascer()
    {
        yield return new WaitForSeconds(1.1f);
        jogador.Renascer(pontoDeControle);
        if (CameraSegueJogador.Instancia != null) CameraSegueJogador.Instancia.EncaixarEm(pontoDeControle);
        if (AoRenascer != null) AoRenascer(pontoDeControle);
    }

    IEnumerator RotinaDeFimDeJogo()
    {
        Terminou = true;
        GerenciadorDeAudio.PararMusica();
        yield return new WaitForSeconds(1.2f);
        GerenciadorDeAudio.Tocar("fim_de_jogo");
        TelaFimDeJogo.Mostrar();
    }

    public void Concluir()
    {
        if (Terminou) return;
        if (Combo > 0) FimDoCombo();
        Terminou = true;
        jogador.Vencer();
        int bonusDeTempo = Mathf.Max(0, Mathf.RoundToInt((tempoIdeal - TempoPassado) * 10f));
        if (tempoDeFuga > 0) bonusDeTempo = Mathf.RoundToInt(TempoDeFugaRestante * 20f);
        int ingredientes = 0;
        foreach (var b in Ingredientes) if (b) ingredientes++;
        ResultadoDaFase resultado = new ResultadoDaFase
        {
            pontos = Pontos + bonusDeTempo,
            tempo = TempoPassado,
            ingredientes = ingredientes,
            nota = CalcularNota(Pontos, ingredientes)
        };
        GerenciadorDoJogo.Instancia.ConcluirFase(resultado);
        GerenciadorDeAudio.PararMusica();
        GerenciadorDeAudio.Tocar("vitoria");
        StartCoroutine(MostrarConcluida(resultado, bonusDeTempo));
    }

    string CalcularNota(int pontos, int ingredientes)
    {
        float pct = pontosMaximos > 0 ? pontos / (float)pontosMaximos : 1f;
        bool rapido = TempoPassado <= tempoIdeal;
        if (pct >= 0.8f && ingredientes == 3 && rapido) return "S";
        if (pct >= 0.6f && ingredientes >= 2) return "A";
        if (pct >= 0.4f) return "B";
        if (pct >= 0.2f) return "C";
        return "D";
    }

    IEnumerator MostrarConcluida(ResultadoDaFase resultado, int bonusDeTempo)
    {
        yield return new WaitForSeconds(1.5f);
        TelaFaseConcluida.Mostrar(this, resultado, bonusDeTempo);
    }
}
