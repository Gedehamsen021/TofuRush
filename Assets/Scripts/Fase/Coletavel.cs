using System.Collections;
using UnityEngine;

public enum TipoDeColetavel { Grao, Shoyu, Ingrediente, Coracao }

public class Coletavel : MonoBehaviour
{
    public TipoDeColetavel tipo;
    public int indiceDoIngrediente;
    public int valor = 10;
    float etapa;
    Vector3 posBase;

    void Start()
    {
        posBase = transform.position;
        etapa = transform.position.x * 0.7f;
    }

    void Update()
    {
        float amp = tipo == TipoDeColetavel.Grao ? 0.06f : 0.12f;
        transform.position = posBase + Vector3.up * Mathf.Sin(Time.time * 4f + etapa) * amp;
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.GetComponent<ControleDoJogador>() == null) return;
        var gf = GerenciadorDaFase.Instancia;
        if (gf == null || gf.Terminou) return;
        switch (tipo)
        {
            case TipoDeColetavel.Grao:
                gf.SomarPontos(valor, transform.position);
                GerenciadorDeAudio.Tocar("pega_grao", 1f + Mathf.Min(gf.Combo, 20) * 0.03f, 0.7f);
                Efeitos.Brilho(transform.position, new Color(1f, 0.9f, 0.5f));
                break;
            case TipoDeColetavel.Shoyu:
                gf.SomarPontos(valor, transform.position);
                GerenciadorDeAudio.Tocar("pega_item");
                Efeitos.Brilho(transform.position, new Color(0.9f, 0.5f, 0.3f));
                break;
            case TipoDeColetavel.Ingrediente:
                gf.PegarIngrediente(indiceDoIngrediente, transform.position);
                GerenciadorDeAudio.Tocar("ingrediente");
                Efeitos.Anel(transform.position, new Color(0.6f, 1f, 0.5f));
                Efeitos.Brilho(transform.position, Color.white);
                PausaDeImpacto.Fazer(0.06f);
                break;
            case TipoDeColetavel.Coracao:
                gf.GanharVida(transform.position);
                GerenciadorDeAudio.Tocar("coracao");
                Efeitos.Brilho(transform.position, new Color(1f, 0.4f, 0.5f));
                break;
        }
        Destroy(gameObject);
    }
}
