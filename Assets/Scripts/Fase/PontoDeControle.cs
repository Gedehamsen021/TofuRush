using System.Collections;
using UnityEngine;

public class PontoDeControle : MonoBehaviour
{
    public Sprite spriteDesligado;
    public Sprite spriteLigado;
    bool ativo;

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (ativo || outro.GetComponent<ControleDoJogador>() == null) return;
        ativo = true;
        var sr = GetComponentInChildren<SpriteRenderer>();
        if (sr && spriteLigado) sr.sprite = spriteLigado;
        if (GerenciadorDaFase.Instancia != null) GerenciadorDaFase.Instancia.DefinirPontoDeControle(transform.position + Vector3.up * 0.1f);
        GerenciadorDeAudio.Tocar("ponto_de_controle");
        Efeitos.Anel(transform.position + Vector3.up * 0.5f, new Color(0.5f, 0.9f, 1f));
    }
}
