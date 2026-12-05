using UnityEngine;
using UnityEngine.UI;

public class MenuPrincipal : MonoBehaviour
{
    [Header("Painéis")]
    [SerializeField] GameObject painelPrincipal;
    [SerializeField] GameObject painelInfo;
    [SerializeField] Text textoInfo;
    [SerializeField] Button primeiroBotao;
    [SerializeField] Button botaoVoltarInfo;

    [Header("Decoração")]
    [SerializeField] RectTransform tofu;
    [SerializeField] RectTransform[] graos;

    [Header("Textos")]
    [SerializeField, TextArea(6, 14)] string textoDosControles;
    [SerializeField, TextArea(6, 14)] string textoDosCreditos;

    [Header("Cena ao clicar em JOGAR")]
    [SerializeField] string cenaJogar = "Introducao";

    Vector2 baseDoTofu;

    void Start()
    {
        Time.timeScale = 1f;
        GerenciadorDeAudio.TocarMusica("menu");
        GerenciadorDeAudio.DefinirLoop(null);
        baseDoTofu = tofu.anchoredPosition;
        painelInfo.SetActive(false);
        painelPrincipal.SetActive(true);
        EstiloDaInterface.Selecionar(primeiroBotao);
    }

    // botões
    public void Tocar()
    {
        TransicaoDeCena.CarregarCena(cenaJogar);
    }
    public void MostrarControles()
    {
        AbrirInfo(textoDosControles);
    }
    public void MostrarCreditos()
    {
        AbrirInfo(textoDosCreditos);
    }

    public void EsconderInfo()
    {
        painelInfo.SetActive(false);
        painelPrincipal.SetActive(true);
        EstiloDaInterface.Selecionar(primeiroBotao);
    }

    public void Sair()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void AbrirInfo(string texto)
    {
        textoInfo.text = EstiloDaInterface.Arrumar(texto);
        painelPrincipal.SetActive(false);
        painelInfo.SetActive(true);
        EstiloDaInterface.Selecionar(botaoVoltarInfo);
    }

    void Update()
    {
        // o Tofu pula no lugar
        tofu.anchoredPosition = baseDoTofu + new Vector2(0, Mathf.Abs(Mathf.Sin(Time.time * 7f)) * 6f);
        for (int i = 0; i < graos.Length; i++)
        {
            var p = graos[i].anchoredPosition;
            p.y -= (20f + i * 2f) * Time.deltaTime;
            p.x -= 30f * Time.deltaTime;
            if (p.y < -20) p.y = 380;
            if (p.x < -20) p.x = 660;
            graos[i].anchoredPosition = p;
            graos[i].localRotation = Quaternion.Euler(0, 0, Time.time * (40 + i * 7));
        }
    }
}
