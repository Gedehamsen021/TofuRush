using UnityEngine;

public class TextoPixelNoMundo : MonoBehaviour
{
    public TextMesh texto;
    public TextMesh sombra;

    public void Definir(string valor, Color c)
    {
        valor = EstiloDaInterface.Arrumar(valor);
        texto.text = valor;
        texto.color = c;
        sombra.text = valor;
        sombra.color = EstiloDaInterface.Tinta;
    }

    public void DefinirAlfa(float a)
    {
        var c = texto.color; c.a = a; texto.color = c;
        c = sombra.color; c.a = a; sombra.color = c;
    }
}
