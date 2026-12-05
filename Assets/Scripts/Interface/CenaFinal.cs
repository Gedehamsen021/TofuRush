using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CenaFinal : MonoBehaviour
{
    [SerializeField] GameObject subtitulo;
    [SerializeField] Text[] linhasDoResultado;
    [SerializeField] Text textoTotal;
    [SerializeField] GameObject grupoDeBotoes;
    [SerializeField] Button primeiroBotao;

    void Start()
    {
        GerenciadorDeAudio.TocarMusica("final");
        subtitulo.SetActive(false);
        foreach (var l in linhasDoResultado) l.gameObject.SetActive(false);
        textoTotal.gameObject.SetActive(false);
        grupoDeBotoes.SetActive(false);
        StartCoroutine(Revelar());
    }

    IEnumerator Revelar()
    {
        GerenciadorDeAudio.Tocar("vitoria");
        yield return new WaitForSeconds(0.6f);
        subtitulo.SetActive(true);

        var gj = GerenciadorDoJogo.Instancia;
        for (int i = 0; i < linhasDoResultado.Length && i < GerenciadorDoJogo.CenasDasFases.Length; i++)
        {
            var txt = linhasDoResultado[i];
            // grade: uma linha por mundo
            if (gj.Resultados.TryGetValue(i, out ResultadoDaFase r))
            {
                txt.text = $"{GerenciadorDoJogo.Codigo(i)} {r.pontos,6} {r.nota}";
                txt.color = Color.Lerp(EstiloDaInterface.Creme, TelaFaseConcluida.CorDaNota(r.nota), 0.5f);
            }
            else txt.text = $"{GerenciadorDoJogo.Codigo(i)} {"-",6} -";
            txt.gameObject.SetActive(true);
            GerenciadorDeAudio.Tocar("pega_grao", 1f + i * 0.06f);
            yield return new WaitForSeconds(0.15f);
        }
        textoTotal.text = EstiloDaInterface.Arrumar($"PONTUAÇÃO TOTAL: {gj.PontosTotais}");
        textoTotal.gameObject.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        grupoDeBotoes.SetActive(true);
        EstiloDaInterface.Selecionar(primeiroBotao);
    }

    // botão
    public void VoltarAoMenu()
    {
        GerenciadorDoJogo.Instancia.IrProMenu();
    }
}
