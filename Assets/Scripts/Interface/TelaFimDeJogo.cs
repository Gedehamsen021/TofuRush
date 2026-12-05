using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TelaFimDeJogo : MonoBehaviour
{
    public static TelaFimDeJogo Instancia { get; private set; }

    [SerializeField] GameObject raiz;
    [SerializeField] Image fundo;
    [SerializeField] GameObject conteudo;
    [SerializeField] GameObject grupoDeBotoes;
    [SerializeField] Button primeiroBotao;

    float alfaDoFundo;

    void Awake()
    {
        Instancia = this;
        alfaDoFundo = fundo.color.a;
        raiz.SetActive(false);
    }

    void OnDestroy() { if (Instancia == this) Instancia = null; }

    public static void Mostrar()
    {
        if (Instancia != null) Instancia.StartCoroutine(Instancia.Revelar());
    }

    IEnumerator Revelar()
    {
        raiz.SetActive(true);
        conteudo.SetActive(false);
        grupoDeBotoes.SetActive(false);
        var c = fundo.color;
        for (float k = 0; k < 1; k += Time.unscaledDeltaTime / 0.5f)
        {
            c.a = k * alfaDoFundo;
            fundo.color = c;
            yield return null;
        }
        c.a = alfaDoFundo;
        fundo.color = c;
        conteudo.SetActive(true);
        yield return new WaitForSecondsRealtime(0.6f);
        grupoDeBotoes.SetActive(true);
        EstiloDaInterface.Selecionar(primeiroBotao);
    }

    // botões
    public void TentarDeNovo()
    {
        GerenciadorDoJogo.Instancia.ReiniciarFase();
    }
    public void IrProMenu()
    {
        GerenciadorDoJogo.Instancia.IrProMenu();
    }
}
