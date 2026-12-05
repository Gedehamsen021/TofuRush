using System.Collections;
using UnityEngine;

public class Gaveta : MonoBehaviour
{
    public float alturaAberta = 4f;
    public float velocidade = 14f;

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        var col = GetComponent<Collider2D>();
        var b = col ? col.bounds : new Bounds(transform.position, Vector3.one);
        Gizmos.color = new Color(0.4f, 1f, 0.5f);
        Gizmos.DrawWireCube(b.center + Vector3.up * alturaAberta, b.size);
    }
#endif

    Vector3 posFechada;
    bool aberto;

    void Awake()
    {
        posFechada = transform.position;
    }

    public void Abrir() { aberto = true; GerenciadorDeAudio.Tocar("gaveta", 1f, 0.7f); }
    public void Fechar() { aberto = false; GerenciadorDeAudio.Tocar("gaveta", 0.8f, 0.7f); }

    void FixedUpdate()
    {
        Vector3 alvo = posFechada + (aberto ? Vector3.up * alturaAberta : Vector3.zero);
        transform.position = Vector3.MoveTowards(transform.position, alvo, velocidade * Time.fixedDeltaTime);
    }
}
