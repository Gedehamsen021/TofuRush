using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChefeGelatina : ChefeBase
{
    [Header("Gelatina")]
    public PedacoDeGelatina prefabPedaco;
    public Projetil prefabCuboDeGelo;
    public Projetil prefabOndaDeGelatina;
    public float forminhaY = 14f;

    public readonly List<PedacoDeGelatina> pedacos = new List<PedacoDeGelatina>();

    protected override void Awake()
    {
        vidaMaxima = 9;
        base.Awake();
        // o Visual é so pra ver ela no editor
        var v = transform.Find("Visual");
        if (v) v.gameObject.SetActive(false);
    }

    protected override IEnumerator Luta()
    {
        // cai do teto
        if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("LÁ VEM ELA!", new Color(1f, 0.5f, 0.6f), 1.5f);
        GerenciadorDeAudio.Tocar("apito", 0.6f, 0.5f);
        var primeiro = Criar(3, new Vector3(transform.position.x, forminhaY), new Vector2(0, -4f));
        while (primeiro != null && !primeiro.Pousou) yield return null;
        float chuva = 4f;
        while (!Derrotado)
        {
            // quando ela já se dividiu
            bool dividida = pedacos.Count > 0 && pedacos[0].tamanho < 3;
            if (dividida)
            {
                chuva -= Time.deltaTime;
                if (chuva <= 0)
                {
                    chuva = Random.Range(2.5f, 4f);
                    float meio = transform.position.x;
                    if (pedacos.Count > 0 && pedacos[0] != null) meio = pedacos[0].transform.position.x;
                    float x = JogadorX + Random.Range(-2f, 2f);
                    SoltarGelo(Mathf.Clamp(x, meio - alcanceDosTiros, meio + alcanceDosTiros));
                }
            }
            pedacos.RemoveAll(b => b == null);
            yield return null;
        }
    }

    public PedacoDeGelatina Criar(int tamanho, Vector3 pos, Vector2 velocidadeInicial)
    {
        var b = Instantiate(prefabPedaco, pos, Quaternion.identity, transform.parent);
        b.Iniciar(this, tamanho, velocidadeInicial);
        pedacos.Add(b);
        return b;
    }

    public Projetil SoltarGelo(float x)
    {
        x = Mathf.Clamp(x, arenaMinX + 1, arenaMaxX - 1);
        var cubo = Atirar(prefabCuboDeGelo, new Vector3(x, forminhaY), new Vector2(0, -2f));
        GerenciadorDeAudio.Tocar("rachadura", 1.3f, 0.4f);
        return cubo;
    }

    public void OndasDeGelatina(Vector3 em)
    {
        Atirar(prefabOndaDeGelatina, em + Vector3.left * 1.2f + Vector3.up * 0.3f, new Vector2(-1, 0));
        Atirar(prefabOndaDeGelatina, em + Vector3.right * 1.2f + Vector3.up * 0.3f, new Vector2(1, 0));
    }

    public void Curar(int quantia)
    {
        Vida = Mathf.Min(vidaMaxima, Vida + quantia);
        if (BarraDoChefe.Instancia != null) BarraDoChefe.Instancia.Definir(Vida);
    }

    protected override IEnumerator SequenciaDeDerrota()
    {
        GerenciadorDeAudio.PararMusica();
        GerenciadorDeAudio.Tocar("chefe_morre");
        if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("GELATINA DESMANCHADA!", new Color(1f, 0.5f, 0.6f), 2f);
        for (int i = 0; i < 6; i++)
        {
            Efeitos.Pedacos(new Vector3(JogadorX + Random.Range(-4f, 4f), chaoY + 1), new Color(1f, 0.35f, 0.45f), 8);
            yield return new WaitForSeconds(0.15f);
        }
        yield return Terminar();
    }
}
