using System.Collections;
using UnityEngine;

public class Quebravel : MonoBehaviour
{
    public int machNecessario = 2;
    public bool quebraComPancada = true;
    public Color corDosPedacos = new Color(0.7f, 0.9f, 1f);
    public int pontos = 10;

    public bool PodeQuebrar(int mach, bool pancada)
    {
        return pancada ? quebraComPancada : mach >= machNecessario;
    }

    public void Quebrar()
    {
        foreach (var c in GetComponents<Collider2D>()) c.enabled = false;
        Efeitos.Pedacos(transform.position, corDosPedacos, 10);
        if (GerenciadorDaFase.Instancia != null) GerenciadorDaFase.Instancia.SomarPontos(pontos, transform.position);
        Destroy(gameObject);
    }
}
