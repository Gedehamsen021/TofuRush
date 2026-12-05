using UnityEngine;

public class PerigoQueSobe : MonoBehaviour
{
    public float velocidade = 1.6f;
    public float maxY = 60f;
    public float reiniciarAbaixo = 7f;
    public float gatilhoY = 6f;

    ControleDoJogador jogador;
    float inicioY;
    bool correndo;

    void Start()
    {
        jogador = FindAnyObjectByType<ControleDoJogador>();
        inicioY = transform.position.y;
        GerenciadorDaFase.AoRenascer += QuandoRenascer;
    }

    void OnDestroy()
    {
        GerenciadorDaFase.AoRenascer -= QuandoRenascer;
    }

    void QuandoRenascer(Vector3 em)
    {
        var p = transform.position;
        p.y = Mathf.Max(inicioY, Mathf.Min(p.y, em.y - reiniciarAbaixo));
        transform.position = p;
    }

    void Update()
    {
        if (jogador == null || GerenciadorDaFase.Instancia == null || GerenciadorDaFase.Instancia.Terminou) return;
        if (!correndo && jogador.transform.position.y > gatilhoY)
        {
            correndo = true;
            if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("O QUEIJO ESTÁ SUBINDO!", new Color(1f, 0.8f, 0.3f), 2f);
            GerenciadorDeAudio.Tocar("alarme", 1f, 0.6f);
        }
        if (!correndo || jogador.Estado == EstadoDoJogador.Morto) return;
        // acelera quando o jogador abre muita distância
        float vao = jogador.transform.position.y - transform.position.y;
        float s = velocidade * (vao > 14f ? 2.2f : 1f);
        var pos = transform.position;
        pos.y = Mathf.Min(maxY, pos.y + s * Time.deltaTime);
        transform.position = pos;
    }

    void OnTriggerStay2D(Collider2D outro)
    {
        var p = outro.GetComponent<ControleDoJogador>();
        if (p != null) p.Matar();
    }
}
