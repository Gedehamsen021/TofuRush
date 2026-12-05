using System.Collections;
using UnityEngine;

public class PratoFinal : MonoBehaviour
{
    bool feito;

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (feito) return;
        var p = outro.GetComponent<ControleDoJogador>();
        if (p == null || p.Estado == EstadoDoJogador.Morto) return;
        feito = true;
        Efeitos.Anel(transform.position + Vector3.up * 0.5f, new Color(1f, 0.85f, 0.3f));
        Efeitos.Brilho(transform.position + Vector3.up, Color.white);
        CameraSegueJogador.Tremer(0.15f, 0.2f);
        if (GerenciadorDaFase.Instancia != null) GerenciadorDaFase.Instancia.Concluir();
    }
}
