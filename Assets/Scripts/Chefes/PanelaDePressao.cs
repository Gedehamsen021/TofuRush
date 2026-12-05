using System.Collections;
using UnityEngine;

public class PanelaDePressao : MonoBehaviour
{
    public ChefeMegaTriturador chefe;
    public Sprite spriteParado;
    public Sprite spriteDisparado;
    bool usado;

    void OnTriggerStay2D(Collider2D outro)
    {
        if (usado) return;
        var p = outro.GetComponent<ControleDoJogador>();
        if (p == null || p.Estado != EstadoDoJogador.PancadaNoChao || p.Velocidade.y > 0) return;
        usado = true;
        p.Quicar(13f);
        StartCoroutine(Disparar());
    }

    IEnumerator Disparar()
    {
        var sr = GetComponentInChildren<SpriteRenderer>();
        sr.sprite = spriteDisparado;
        GerenciadorDeAudio.Tocar("apito", 1.3f, 0.6f);
        GerenciadorDeAudio.Tocar("canhao");
        CameraSegueJogador.Tremer(0.15f, 0.15f);
        var visual = sr.transform;
        visual.SetParent(null);
        // voa girando até a boca do chefe
        while (chefe != null && !chefe.Derrotado)
        {
            Vector3 alvo = chefe.transform.position + Vector3.up * 2.5f;
            visual.position = Vector3.MoveTowards(visual.position, alvo, 28f * Time.deltaTime);
            visual.Rotate(0, 0, 900f * Time.deltaTime);
            if (Vector3.Distance(visual.position, alvo) < 0.5f) break;
            yield return null;
        }
        if (chefe != null) chefe.PanelaAcertou();
        Efeitos.Pedacos(visual.position, new Color(0.7f, 0.75f, 0.8f), 10);
        Destroy(visual.gameObject);
    }
}
