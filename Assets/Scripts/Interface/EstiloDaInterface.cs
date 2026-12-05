using UnityEngine;
using UnityEngine.EventSystems;

public static class EstiloDaInterface
{
    public static readonly Color Tinta = new Color(0.16f, 0.09f, 0.14f);
    public static readonly Color Creme = new Color(1f, 0.96f, 0.86f);
    public static readonly Color CorDestaque = new Color(1f, 0.78f, 0.25f);
    public static readonly Color Vermelho = new Color(0.93f, 0.27f, 0.25f);
    public static readonly Color CorDoPainel = new Color(0.16f, 0.09f, 0.14f, 0.88f);

    public static string Arrumar(string s)
    {
        if (string.IsNullOrEmpty(s)) return s;
        var sb = new System.Text.StringBuilder(s.Length);
        foreach (char ch in s)
        {
            switch (ch)
            {
                case 'Á': case 'À': case 'Â': case 'Ã': sb.Append('A'); break;
                case 'É': case 'Ê': sb.Append('E'); break;
                case 'Í': sb.Append('I'); break;
                case 'Ó': case 'Ô': case 'Õ': sb.Append('O'); break;
                case 'Ú': case 'Ü': sb.Append('U'); break;
                case 'Ç': sb.Append('C'); break;
                default: sb.Append(ch); break;
            }
        }
        return sb.ToString();
    }

    // deixa a textura da fonte em pixel sem filtro
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void FontePixelNitida()
    {
        var fonte2 = Resources.Load<Font>("Fontes/PressStart2P-Regular");
        if (fonte2 != null && fonte2.material != null && fonte2.material.mainTexture != null)
            fonte2.material.mainTexture.filterMode = FilterMode.Point;
    }

    // seleciona um botão
    public static void Selecionar(UnityEngine.UI.Selectable s)
    {
        if (s == null || EventSystem.current == null) return;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(s.gameObject);
    }
}
