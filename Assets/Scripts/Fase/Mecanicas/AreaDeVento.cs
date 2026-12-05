using UnityEngine;

// área que empurra o jogador e objetos soltos
[RequireComponent(typeof(BoxCollider2D))]
public class AreaDeVento : MonoBehaviour
{
    public Vector2 empurrao = new Vector2(6, 0);
    public bool alterna;
    public float tempoLigado = 2f;
    public float tempoDesligado = 2f;
    public float desloc;
    public GameObject visualLigado;
    public bool EstaLigado { get; private set; } = true;

    float tempoParticula;
    BoxCollider2D caixa;

    void Awake()
    {
        caixa = GetComponent<BoxCollider2D>();
        caixa.isTrigger = true;
    }

    void Update()
    {
        if (alterna)
        {
            float t = Mathf.Repeat(Time.time + desloc, tempoLigado + tempoDesligado);
            EstaLigado = t < tempoLigado;
        }
        if (visualLigado) visualLigado.SetActive(EstaLigado);
        if (!EstaLigado) return;

        // risquinhos de vento
        tempoParticula -= Time.deltaTime;
        if (tempoParticula <= 0)
        {
            tempoParticula = 0.08f;
            var b = caixa.bounds;
            var p = new Vector3(Random.Range(b.min.x, b.max.x), Random.Range(b.min.y, b.max.y));
            Vector2 dir = empurrao.normalized;
            Efeitos.Risco(p, dir * Mathf.Max(4f, empurrao.magnitude * 0.6f), new Color(1, 1, 1, 0.5f));
        }
    }

    void OnTriggerStay2D(Collider2D outro)
    {
        if (!EstaLigado) return;
        var p = outro.GetComponent<ControleDoJogador>();
        if (p != null) { p.SomarVento(empurrao); return; }
        var rb = outro.attachedRigidbody;
        if (rb != null && rb.bodyType == RigidbodyType2D.Dynamic) rb.AddForce(new Vector2(empurrao.x * 3f, empurrao.y * 0.5f) * rb.mass);
    }
}
