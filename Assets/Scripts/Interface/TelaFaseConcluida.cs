using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TelaFaseConcluida : MonoBehaviour
{
    public static TelaFaseConcluida Instancia { get; private set; }

    [SerializeField] GameObject raiz;
    [SerializeField] Text nomeDaFase;
    [SerializeField] GameObject[] linhas;
    [SerializeField] Text[] valoresDasLinhas;
    [SerializeField] GameObject grupoDaNota;
    [SerializeField] Text textoDaNota;
    [SerializeField] GameObject grupoDeBotoes;
    [SerializeField] BotaoDoMenu botaoProximo;

    void Awake()
    {
        Instancia = this;
        raiz.SetActive(false);
    }

    void OnDestroy() { if (Instancia == this) Instancia = null; }

    public static void Mostrar(GerenciadorDaFase gf, ResultadoDaFase resultado, int bonusDeTempo)
    {
        if (Instancia != null) Instancia.StartCoroutine(Instancia.Revelar(gf, resultado, bonusDeTempo));
    }

    IEnumerator Revelar(GerenciadorDaFase gf, ResultadoDaFase resultado, int bonusDeTempo)
    {
        raiz.SetActive(true);
        grupoDaNota.SetActive(false);
        grupoDeBotoes.SetActive(false);
        foreach (var r in linhas) r.SetActive(false);
        nomeDaFase.text = EstiloDaInterface.Arrumar(gf.tituloDaFase.ToUpper());

        string[] valores =
        {
            gf.Pontos.ToString(),
            bonusDeTempo.ToString(),
            $"{(int)resultado.tempo / 60}:{(int)resultado.tempo % 60:00}",
            $"{resultado.ingredientes}/3",
            resultado.pontos.ToString(),
        };
        for (int i = 0; i < linhas.Length; i++)
        {
            yield return new WaitForSecondsRealtime(0.25f);
            GerenciadorDeAudio.Tocar("pega_grao", 1f + i * 0.1f);
            valoresDasLinhas[i].text = valores[i];
            linhas[i].SetActive(true);
        }

        yield return new WaitForSecondsRealtime(0.5f);
        grupoDaNota.SetActive(true);
        textoDaNota.text = resultado.nota;
        textoDaNota.color = CorDaNota(resultado.nota);
        GerenciadorDeAudio.Tocar(resultado.nota == "S" || resultado.nota == "A" ? "nota_boa" : "nota");
        for (float k = 0; k < 1; k += Time.unscaledDeltaTime / 0.3f)
        {
            textoDaNota.rectTransform.localScale = Vector3.one * Mathf.Lerp(3f, 1f, k);
            yield return null;
        }
        textoDaNota.rectTransform.localScale = Vector3.one;

        yield return new WaitForSecondsRealtime(0.3f);
        bool ultimo = gf.indiceDaFase >= GerenciadorDoJogo.CenasDasFases.Length - 1;
        botaoProximo.textoBase = ultimo ? "CONTINUAR" : "PRÓXIMA FASE";
        grupoDeBotoes.SetActive(true);
        EstiloDaInterface.Selecionar(botaoProximo.GetComponent<Button>());
    }

    // botões
    public void ProximaFase()
    {
        GerenciadorDoJogo.Instancia.ProximaFase();
    }
    public void JogarDeNovo()
    {
        GerenciadorDoJogo.Instancia.ReiniciarFase();
    }
    public void IrProMenu()
    {
        GerenciadorDoJogo.Instancia.IrProMenu();
    }

    public static Color CorDaNota(string r) =>
        r == "S" ? new Color(1f, 0.85f, 0.2f) : r == "A" ? new Color(0.5f, 1f, 0.5f) : r == "B" ? new Color(0.5f, 0.85f, 1f) : r == "C" ? new Color(1f, 0.6f, 0.3f) : new Color(0.8f, 0.6f, 0.7f);
}
