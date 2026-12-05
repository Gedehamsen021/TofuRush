using UnityEngine;
using UnityEngine.UI;

public class Placa : MonoBehaviour
{
    [TextArea] public string texto;

    [Header("Balão")]
    [SerializeField] CanvasGroup balao;
    [SerializeField] Text textoDoBalao;
    [SerializeField] RectTransform corpoDoBalao;
    [SerializeField] float velocidadeDaTransicao = 7f;

    bool perto;
    float k;

    void Awake()
    {
        DefinirTexto(texto);
        balao.alpha = 0;
        corpoDoBalao.localScale = Vector3.zero;
    }

    // troca o texto da placa e do balão
    public void DefinirTexto(string valor)
    {
        texto = valor;
        if (textoDoBalao != null) textoDoBalao.text = EstiloDaInterface.Arrumar(valor);
    }

    void Update()
    {
        float alvo = perto ? 1f : 0f;
        if (Mathf.Approximately(k, alvo)) return;
        k = Mathf.MoveTowards(k, alvo, Time.deltaTime * velocidadeDaTransicao);
        balao.alpha = k;
        float s = perto ? 1f + 0.15f * Mathf.Sin(k * Mathf.PI) : k;
        corpoDoBalao.localScale = new Vector3(s, s, 1f);
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.GetComponent<ControleDoJogador>() != null)
        {
            if (!perto) GerenciadorDeAudio.Tocar("menu_move", 1.2f, 0.5f);
            perto = true;
        }
    }

    void OnTriggerExit2D(Collider2D outro)
    {
        if (outro.GetComponent<ControleDoJogador>() != null) perto = false;
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (textoDoBalao != null && !Application.isPlaying) textoDoBalao.text = EstiloDaInterface.Arrumar(texto);
    }
#endif
}
