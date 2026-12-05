using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    public static HUD Instancia { get; private set; }

    [Header("Vidas")]
    [SerializeField] Image[] coracoes;
    [SerializeField] Sprite coracaoCheio;
    [SerializeField] Sprite coracaoVazio;

    [Header("Pontuação e combo")]
    [SerializeField] Text textoDosPontos;
    [SerializeField] Text textoDoCombo;
    [SerializeField] GameObject grupoDoCombo;
    [SerializeField] RectTransform preenchimentoDoCombo;

    [Header("Ingredientes e tempo")]
    [SerializeField] Image[] espacosDosIngredientes;
    [SerializeField] Sprite[] iconesDosIngredientes;
    [SerializeField] Sprite espacoVazio;
    [SerializeField] Text textoDoTempo;

    [Header("Mach")]
    [SerializeField] Text textoMach;
    [SerializeField] RectTransform[] preenchimentosMach;

    [Header("Mensagens")]
    [SerializeField] Text textoDaMensagem;
    [SerializeField] RectTransform painelDaFaixa;
    [SerializeField] Text tituloDaFaixa;
    [SerializeField] Text subtituloDaFaixa;

    GerenciadorDaFase nivel;
    ControleDoJogador jogador;
    int pontosMostrados;
    float larguraDoCombo, larguraMach;
    int limiteMach = 3;
    float tremorRoubo;
    Image[] fundosMach;
    Color[] coresDoFundoMach;
    Coroutine rotinaMensagem;

    void Awake()
    {
        Instancia = this;
        larguraDoCombo = preenchimentoDoCombo.sizeDelta.x;
        larguraMach = preenchimentosMach[0].sizeDelta.x;
        fundosMach = new Image[preenchimentosMach.Length];
        coresDoFundoMach = new Color[preenchimentosMach.Length];
        for (int i = 0; i < preenchimentosMach.Length; i++)
        {
            fundosMach[i] = preenchimentosMach[i].parent.GetComponent<Image>();
            if (fundosMach[i]) coresDoFundoMach[i] = fundosMach[i].color;
        }
    }

    void OnDestroy() { if (Instancia == this) Instancia = null; }

    void Start()
    {
        nivel = GerenciadorDaFase.Instancia;
        jogador = nivel != null ? nivel.jogador : FindAnyObjectByType<ControleDoJogador>();
        if (GerenciadorDoJogo.Instancia != null) pontosMostrados = GerenciadorDoJogo.Instancia.PontosNoInicioDaFase;
    }

    public static Color CorDoMach(int nivel) =>
        nivel == 1 ? new Color(0.45f, 0.85f, 1f) : nivel == 2 ? new Color(1f, 0.8f, 0.25f) : new Color(1f, 0.33f, 0.3f);

    void Update()
    {
        if (nivel == null) return;
        int vidas = nivel.Vidas;
        for (int i = 0; i < coracoes.Length; i++)
        {
            coracoes[i].gameObject.SetActive(i < Mathf.Max(GerenciadorDoJogo.VidasIniciais, vidas));
            coracoes[i].sprite = i < vidas ? coracaoCheio : coracaoVazio;
            float pulso = (i == vidas - 1 && vidas == 1) ? 1f + 0.15f * Mathf.Abs(Mathf.Sin(Time.time * 6f)) : 1f;
            coracoes[i].rectTransform.localScale = Vector3.one * pulso;
        }

        int alvo = nivel.Pontos + GerenciadorDoJogo.Instancia.PontosNoInicioDaFase;
        pontosMostrados = (int)Mathf.MoveTowards(pontosMostrados, alvo, Mathf.Max(10, Mathf.Abs(alvo - pontosMostrados) * 8f * Time.deltaTime));
        textoDosPontos.text = pontosMostrados.ToString("0000000");

        bool combo = nivel.Combo > 0;
        textoDoCombo.gameObject.SetActive(combo);
        grupoDoCombo.SetActive(combo);
        if (combo)
        {
            textoDoCombo.text = $"COMBO {nivel.Combo}  +{nivel.ComboPendente}";
            preenchimentoDoCombo.sizeDelta = new Vector2(larguraDoCombo * nivel.TempoDoCombo / GerenciadorDaFase.DuracaoDoCombo, preenchimentoDoCombo.sizeDelta.y);
            float s = 1f + 0.08f * Mathf.Max(0, Mathf.Sin(Time.time * 10f));
            textoDoCombo.rectTransform.localScale = Vector3.one * s;
        }

        for (int i = 0; i < espacosDosIngredientes.Length; i++)
            espacosDosIngredientes[i].sprite = nivel.Ingredientes[i] ? iconesDosIngredientes[i] : espacoVazio;

        if (nivel.tempoDeFuga > 0)
        {
            float r = nivel.TempoDeFugaRestante;
            textoDoTempo.text = $"{(int)r / 60}:{(int)r % 60:00}";
            textoDoTempo.color = r < 20 && Mathf.Repeat(Time.time * 4, 1) < 0.5f ? EstiloDaInterface.Vermelho : EstiloDaInterface.Creme;
            textoDoTempo.fontSize = 16;
        }
        else
        {
            float e = nivel.TempoPassado;
            textoDoTempo.text = $"{(int)e / 60}:{(int)e % 60:00}";
        }

        int mach = jogador != null ? jogador.NivelMach : 0;
        float prog = jogador != null ? jogador.ProgressoMach : 0;
        for (int i = 0; i < preenchimentosMach.Length; i++)
        {
            float preenchimento = mach > i + 1 ? 1f : mach == i + 1 ? (i == 2 ? 1f : Mathf.Max(0.25f, prog)) : 0f;
            if (mach == i + 1 && i < 2) preenchimento = 1f;
            if (mach == i && i > 0) preenchimento = prog;
            preenchimentosMach[i].sizeDelta = new Vector2(larguraMach * preenchimento, preenchimentosMach[i].sizeDelta.y);
        }
        for (int i = 0; i < preenchimentosMach.Length; i++)
        {
            bool travado = i >= limiteMach;
            if (travado) preenchimentosMach[i].sizeDelta = new Vector2(0, preenchimentosMach[i].sizeDelta.y);
            if (fundosMach[i]) fundosMach[i].color = travado ? new Color(0.35f, 0.12f, 0.15f, 0.9f) : coresDoFundoMach[i];
        }
        textoMach.text = limiteMach == 0 ? "MACH ???" : mach > 0 ? "MACH " + mach : "MACH";
        textoMach.color = limiteMach == 0 ? EstiloDaInterface.Vermelho : mach > 0 ? CorDoMach(mach) : EstiloDaInterface.Creme;
        // o medidor treme quando é roubado
        var medidor = textoMach.transform.parent as RectTransform;
        if (tremorRoubo > 0)
        {
            tremorRoubo -= Time.deltaTime;
            medidor.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.time * 60f) * 8f * tremorRoubo);
            medidor.localScale = Vector3.one * (1f + 0.2f * tremorRoubo);
        }
        else { medidor.localRotation = Quaternion.identity; medidor.localScale = Vector3.one; }
    }

    // limite de Mach
    public void DefinirLimiteDoMach(int limite, bool roubado)
    {
        limiteMach = Mathf.Clamp(limite, 0, 3);
        tremorRoubo = roubado ? 1.2f : 0.5f;
    }

    public void MostrarMensagem(string texto, Color cor, float duracaoTotal)
    {
        if (rotinaMensagem != null) StopCoroutine(rotinaMensagem);
        rotinaMensagem = StartCoroutine(RotinaDaMensagem(texto, cor, duracaoTotal));
    }

    IEnumerator RotinaDaMensagem(string texto, Color cor, float duracaoTotal)
    {
        textoDaMensagem.gameObject.SetActive(true);
        textoDaMensagem.text = EstiloDaInterface.Arrumar(texto);
        textoDaMensagem.color = cor;
        float t = 0;
        while (t < duracaoTotal)
        {
            float k = Mathf.Min(1, t / 0.15f);
            textoDaMensagem.rectTransform.localScale = Vector3.one * Mathf.Lerp(1.6f, 1f, k);
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        textoDaMensagem.gameObject.SetActive(false);
    }

    public void MostrarFaixa(string titulo, string sub, float duracaoTotal)
    {
        StartCoroutine(RotinaDaFaixa(titulo, sub, duracaoTotal));
    }

    IEnumerator RotinaDaFaixa(string titulo, string sub, float duracaoTotal)
    {
        painelDaFaixa.gameObject.SetActive(true);
        tituloDaFaixa.text = EstiloDaInterface.Arrumar(titulo);
        subtituloDaFaixa.text = EstiloDaInterface.Arrumar(sub);
        float y = painelDaFaixa.anchoredPosition.y;
        for (float t = 0; t < 1; t += Time.unscaledDeltaTime / 0.25f)
        {
            painelDaFaixa.anchoredPosition = new Vector2(Mathf.Lerp(-700, 0, 1 - (1 - t) * (1 - t)), y);
            yield return null;
        }
        painelDaFaixa.anchoredPosition = new Vector2(0, y);
        yield return new WaitForSecondsRealtime(duracaoTotal);
        for (float t = 0; t < 1; t += Time.unscaledDeltaTime / 0.25f)
        {
            painelDaFaixa.anchoredPosition = new Vector2(Mathf.Lerp(0, 700, t * t), y);
            yield return null;
        }
        painelDaFaixa.anchoredPosition = new Vector2(0, y);
        painelDaFaixa.gameObject.SetActive(false);
    }

}
