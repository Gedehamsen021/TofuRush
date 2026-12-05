using UnityEngine;
using UnityEngine.UI;

public class BarraDoChefe : MonoBehaviour
{
    public static BarraDoChefe Instancia { get; private set; }

    [SerializeField] GameObject raiz;
    [SerializeField] Text textoDoNome;
    [SerializeField] RectTransform preenchimento;
    [SerializeField] RectTransform atrasoDoPreenchimento;

    float largura;
    int max = 1;
    float mostrado = 1f, atrasoDaBarra = 1f, alvo = 1f;

    void Awake()
    {
        Instancia = this;
        largura = preenchimento.sizeDelta.x;
        raiz.SetActive(false);
    }

    void OnDestroy() { if (Instancia == this) Instancia = null; }

    public void Mostrar(string nomeDoChefe, int vidaMaxima)
    {
        max = Mathf.Max(1, vidaMaxima);
        textoDoNome.text = EstiloDaInterface.Arrumar(nomeDoChefe.ToUpper());
        mostrado = atrasoDaBarra = alvo = 0f;
        raiz.SetActive(true);
    }

    public void Definir(int vida)
    {
        alvo = Mathf.Clamp01(vida / (float)max);
    }

    public void Esconder()
    {
        raiz.SetActive(false);
    }

    void Update()
    {
        if (!raiz.activeSelf) return;
        mostrado = Mathf.MoveTowards(mostrado, alvo, Time.unscaledDeltaTime * 1.5f);
        atrasoDaBarra = alvo < atrasoDaBarra ? Mathf.MoveTowards(atrasoDaBarra, alvo, Time.unscaledDeltaTime * 0.5f) : mostrado;
        preenchimento.sizeDelta = new Vector2(largura * mostrado, preenchimento.sizeDelta.y);
        atrasoDoPreenchimento.sizeDelta = new Vector2(largura * atrasoDaBarra, atrasoDoPreenchimento.sizeDelta.y);
    }
}
