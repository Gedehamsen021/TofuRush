using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// visual de botão de menu
[RequireComponent(typeof(Button))]
public class BotaoDoMenu : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler
{
    public Text rotulo;
    public string textoBase = "BOTÃO";
    public Color corNormal = new Color(1f, 0.96f, 0.86f);
    public Color corSelecionada = new Color(1f, 0.78f, 0.25f);

    bool selecionado;

    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() => GerenciadorDeAudio.Tocar("menu_seleciona"));
    }

    void OnDisable()
    {
        selecionado = false;
    }

    public void OnSelect(BaseEventData e)
    {
        selecionado = true;
        GerenciadorDeAudio.Tocar("menu_move");
    }

    public void OnDeselect(BaseEventData e)
    {
        selecionado = false;
    }

    public void OnPointerEnter(PointerEventData e)
    {
        EstiloDaInterface.Selecionar(GetComponent<Selectable>());
    }

    void Update()
    {
        if (rotulo == null) return;
        rotulo.text = EstiloDaInterface.Arrumar(selecionado ? "> " + textoBase + " <" : textoBase);
        rotulo.color = selecionado ? corSelecionada : corNormal;
        float s = selecionado ? 1f + 0.04f * Mathf.Sin(Time.unscaledTime * 8f) : 1f;
        rotulo.rectTransform.localScale = new Vector3(s, s, 1);
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (rotulo != null && !Application.isPlaying) rotulo.text = EstiloDaInterface.Arrumar(textoBase);
    }
#endif
}
