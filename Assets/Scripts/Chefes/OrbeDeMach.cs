using System.Collections;
using UnityEngine;

public class OrbeDeMach : MonoBehaviour
{
    int nivel = 1;
    bool pego;

    public void CuspirEm(ControleDoJogador jogador, int nivelMach)
    {
        nivel = nivelMach;
        StartCoroutine(Voar(jogador));
    }

    IEnumerator Voar(ControleDoJogador jogador)
    {
        Vector3 a = transform.position;
        for (float t = 0; t < 0.7f; t += Time.deltaTime)
        {
            float k = t / 0.7f;
            // vai seguindo o jogador num arco
            Vector3 alvo = jogador.transform.position + Vector3.up * 0.8f;
            transform.position = Vector3.Lerp(a, alvo, k) + Vector3.up * 3f * 4f * k * (1 - k);
            if (Random.value < 0.3f) Efeitos.Brilho(transform.position, HUD.CorDoMach(nivel));
            yield return null;
        }
        Pegar(jogador);
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        var p = outro.GetComponent<ControleDoJogador>();
        if (p != null) Pegar(p);
    }

    void Pegar(ControleDoJogador p)
    {
        if (pego || p == null || p.Estado == EstadoDoJogador.Morto) return;
        pego = true;
        p.DefinirMachMaximo(Mathf.Max(p.MachMaximo, nivel));
        if (HUD.Instancia != null) HUD.Instancia.DefinirLimiteDoMach(p.MachMaximo, false);
        if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem($"MACH {nivel} DE VOLTA!", HUD.CorDoMach(nivel), 1.5f);
        GerenciadorDeAudio.Tocar("recupera");
        Efeitos.Anel(transform.position, HUD.CorDoMach(nivel));
        Destroy(gameObject);
    }
}
