using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// estado persistente entre cenas
[DefaultExecutionOrder(-100)]
public class GerenciadorDoJogo : MonoBehaviour
{
    public const int VidasIniciais = 3;
    public const int VidasMaximas = 5;

    // 5 mundos com 3 estágios
    public static readonly string[] CenasDasFases =
    {
        "Fase1-1", "Fase1-2", "Fase1-3",
        "Fase2-1", "Fase2-2", "Fase2-3",
        "Fase3-1", "Fase3-2", "Fase3-3",
        "Fase4-1", "Fase4-2", "Fase4-3",
        "Fase5-1", "Fase5-2", "Fase5-3",
    };
    public static readonly string[] TitulosDasFases =
    {
        "A Geladeira", "O Freezer", "Madame Gelatina",
        "A Bancada", "A Gaveta", "Liquidificador Turbo",
        "O Fogão", "O Forno", "O Panelão",
        "A Pia", "O Escorredor", "O Triturador",
        "Esteira de Sushi", "O Banquete", "A Revanche",
    };
    public static readonly string[] NomesDosMundos = { "GELADEIRA", "BANCADA", "FOGÃO", "PIA", "BANQUETE" };

    public static string Codigo(int indice)
    {
        return $"{indice / 3 + 1}-{indice % 3 + 1}";
    }
    public static bool EhChefe(int indice)
    {
        return indice % 3 == 2;
    }

    static GerenciadorDoJogo instancia;
    public static GerenciadorDoJogo Instancia
    {
        get
        {
            if (instancia == null) instancia = FindAnyObjectByType<GerenciadorDoJogo>();
            return instancia;
        }
    }

    public int Vidas { get; set; } = VidasIniciais;
    public int PontosTotais { get; private set; }
    public int PontosNoInicioDaFase { get; private set; }
    public int FaseAtual { get; private set; } = -1;

    // melhor resultado por fase
    public readonly Dictionary<int, ResultadoDaFase> Resultados = new Dictionary<int, ResultadoDaFase>();

    void Awake()
    {
        if (instancia != null && instancia != this) { Destroy(gameObject); return; }
        instancia = this;
        DontDestroyOnLoad(gameObject);
        Application.targetFrameRate = 120;
    }

    public void NovoJogo()
    {
        Vidas = VidasIniciais;
        PontosTotais = 0;
        PontosNoInicioDaFase = 0;
        Resultados.Clear();
        CarregarFase(0);
    }

    public void CarregarFase(int indice)
    {
        FaseAtual = indice;
        PontosNoInicioDaFase = PontosTotais;
        TransicaoDeCena.CarregarCena(CenasDasFases[indice]);
    }

    public void ReiniciarFase()
    {
        PontosTotais = PontosNoInicioDaFase;
        if (Vidas <= 0) Vidas = VidasIniciais;
        TransicaoDeCena.CarregarCena(CenasDasFases[Mathf.Max(0, FaseAtual)]);
    }

    public void ConcluirFase(ResultadoDaFase resultado)
    {
        PontosTotais = PontosNoInicioDaFase + resultado.pontos;
        if (!Resultados.TryGetValue(FaseAtual, out ResultadoDaFase velho) || velho.pontos < resultado.pontos)
            Resultados[FaseAtual] = resultado;
    }

    public void ProximaFase()
    {
        int proximo = FaseAtual + 1;
        if (proximo >= CenasDasFases.Length) TransicaoDeCena.CarregarCena("Final");
        else CarregarFase(proximo);
    }

    public void IrProMenu()
    {
        TransicaoDeCena.CarregarCena("MenuPrincipal");
    }

    public void GarantirIndiceDaFase(int indice)
    {
        if (FaseAtual != indice)
        {
            FaseAtual = indice;
            PontosNoInicioDaFase = PontosTotais;
        }
    }
}

[System.Serializable]
public struct ResultadoDaFase
{
    public int pontos;
    public float tempo;
    public int ingredientes;
    public string nota;
}
